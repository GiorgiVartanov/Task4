using Task4.Models.Helper;
using System.Text.Json;
using Task4.Constants;

namespace Task4.Services.Helper;

public sealed class MoveHelperService : IMoveHelperService
{
    private readonly IGroqChatClient groqChatClient;
    private readonly IMoveHelperTools moveHelperTools;
    private readonly IConfiguration configuration;
    private readonly IMoveHelperPromptBuilder moveHelperPromptBuilder;
    public MoveHelperService(IGroqChatClient groqChatClient, IMoveHelperTools moveHelperTools, IConfiguration configuration) : this(groqChatClient, moveHelperTools, configuration, new MoveHelperPromptBuilder())
    {

    }
    public MoveHelperService(IGroqChatClient groqChatClient, IMoveHelperTools moveHelperTools, IConfiguration configuration, IMoveHelperPromptBuilder moveHelperPromptBuilder)
    {
        this.groqChatClient = groqChatClient;
        this.moveHelperTools = moveHelperTools;
        this.configuration = configuration;
        this.moveHelperPromptBuilder = moveHelperPromptBuilder;

    }
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    }
   ;
    public async Task<string> AskAsync(string question, IReadOnlyList<string> moveTitles, IReadOnlyList<ConversationMessage> history, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(configuration["GROQ_API_KEY"]))
        {
            throw new InvalidOperationException("The helper is not configured yet. Add GROQ_API_KEY to the server environment.");
        }
        var messages = BuildMessages(question, moveTitles, history);

        return await RunToolLoopAsync(messages, moveTitles, cancellationToken);
    }
    private List<object> BuildMessages(string question, IReadOnlyList<string> moveTitles, IReadOnlyList<ConversationMessage> conversationHistory)
    {
        var messages = new List<object> {
 new {
 role = "system", content = moveHelperPromptBuilder.Build(moveTitles)
}

}
       ;
        messages.AddRange(conversationHistory.Select(message => new
        {
            role = message.Role,
            content = message.Content
        }
       ));
        messages.Add(new
        {
            role = "user",
            content = question
        }
       );

        return messages;
    }
    private async Task<string> RunToolLoopAsync(List<object> messages, IReadOnlyList<string> moveTitles, CancellationToken cancellationToken)
    {
        var model = configuration["GROQ_MODEL"] ?? HelperConstants.DefaultModel;
        for (var iteration = 0;
        iteration < HelperConstants.MaximumToolIterations;
        iteration++)
        {
            using var payload = JsonSerializer.SerializeToDocument(new
            {
                model,
                temperature = 0.2,
                max_tokens = 400,
                messages,
                tools = MoveHelperToolDefinitions.Create()
            }
           , JsonOptions);
            using var completion = await groqChatClient.CompleteAsync(payload, cancellationToken);
            var assistantMessage = GetAssistantMessage(completion);
            if (TryGetFinalAnswer(assistantMessage, out var answer)) return answer;
            var toolCalls = assistantMessage.GetProperty("tool_calls");
            messages.Add(JsonSerializer.Deserialize<JsonElement>(assistantMessage.GetRawText()));
            ExecuteToolCalls(toolCalls, messages, moveTitles);

        }

        throw new HttpRequestException("The helper exceeded its tool-call limit.");
    }
    private static JsonElement GetAssistantMessage(JsonDocument completion)
    {
        return completion.RootElement.GetProperty("choices")[0].GetProperty("message");
    }
    private static bool TryGetFinalAnswer(JsonElement assistantMessage, out string answer)
    {
        if (assistantMessage.TryGetProperty("tool_calls", out var toolCalls) && toolCalls.GetArrayLength() > 0)
        {
            answer = string.Empty;

            return false;
        }
        answer = assistantMessage.TryGetProperty("content", out var content) ? content.GetString() ?? string.Empty : string.Empty;

        return true;
    }
    private void ExecuteToolCalls(JsonElement toolCalls, List<object> messages, IReadOnlyList<string> moveTitles)
    {
        foreach (var toolCall in toolCalls.EnumerateArray())
        {
            var functionCall = toolCall.GetProperty("function");
            var toolName = functionCall.GetProperty("name").GetString() ?? string.Empty;
            var argumentsJson = functionCall.GetProperty("arguments").GetString() ?? "{}";
            using var arguments = JsonDocument.Parse(argumentsJson);
            var toolResult = moveHelperTools.Execute(toolName, arguments.RootElement, moveTitles);
            messages.Add(new
            {
                role = "tool",
                tool_call_id = toolCall.GetProperty("id").GetString(),
                content = JsonSerializer.Serialize(toolResult)
            }
           );

        }

    }

}