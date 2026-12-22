using System.Text.Json;

using Task4.Constants;
using Task4.Models.Helper;

namespace Task4.Services.Helper;

public sealed class MoveHelperService : IMoveHelperService
{
    private readonly IGroqChatClient groqChatClient;
    private readonly IMoveHelperTools moveHelperTools;
    private readonly IConfiguration configuration;
    private readonly IMoveHelperPromptBuilder moveHelperPromptBuilder;

    public MoveHelperService(
        IGroqChatClient groqChatClient,
        IMoveHelperTools moveHelperTools,
        IConfiguration configuration) : this(
            groqChatClient,
            moveHelperTools,
            configuration,
            new MoveHelperPromptBuilder())
    {
    }

    public MoveHelperService(
        IGroqChatClient groqChatClient,
        IMoveHelperTools moveHelperTools,
        IConfiguration configuration,
        IMoveHelperPromptBuilder moveHelperPromptBuilder)
    {
        this.groqChatClient = groqChatClient;
        this.moveHelperTools = moveHelperTools;
        this.configuration = configuration;
        this.moveHelperPromptBuilder = moveHelperPromptBuilder;
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    private const string EmptyAnswerFallback =
        "I couldn't form an answer just now. Try asking about the current score, moves, rules, recent rounds, or strategy.";

    public async Task<string> AskAsync(
        string question,
        IReadOnlyList<string> moveTitles,
        int playerScore,
        int computerScore,
        IReadOnlyList<RecentRound> recentRounds,
        IReadOnlyList<ConversationMessage> history,
        CancellationToken cancellationToken)
    {
        if (IsGameNameQuestion(question))
        {
            var currentMoves = string.Join(", ", moveTitles);

            return $"This game is called Rock Paper Scissors and much more! It currently uses {moveTitles.Count} " +
                $"moves: {currentMoves}. To add moves, click Settings, then click Add moves.";
        }

        if (string.IsNullOrWhiteSpace(configuration["GROQ_API_KEY"]))
        {
            throw new InvalidOperationException("The helper is not configured yet. Add GROQ_API_KEY to the server environment.");
        }

        var messages = BuildMessages(question, moveTitles, playerScore, computerScore, recentRounds, history);

        return await RunToolLoopAsync(messages, moveTitles, cancellationToken);
    }

    private static bool IsGameNameQuestion(string question)
    {
        var normalizedQuestion = string.Join(
            " ",
            question
                .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                .Select(word => new string(
                    word
                        .Where(char.IsLetterOrDigit)
                        .Select(char.ToLowerInvariant)
                        .ToArray())));

        return normalizedQuestion is
            "what game is it" or
            "what game is this" or
            "what game is it called" or
            "what game are we playing" or
            "what is the game called" or
            "whats the game called" or
            "what is this game called" or
            "whats this game called" or
            "what is the name of this game" or
            "whats the name of this game" or
            "name of this game" or
            "whats it called";
    }

    private List<object> BuildMessages(
        string question,
        IReadOnlyList<string> moveTitles,
        int playerScore,
        int computerScore,
        IReadOnlyList<RecentRound> recentRounds,
        IReadOnlyList<ConversationMessage> conversationHistory)
    {
        var messages = new List<object>
        {
            new
            {
                role = "system",
                content = moveHelperPromptBuilder.Build(moveTitles, playerScore, computerScore, recentRounds)
            }
        };
        messages.AddRange(conversationHistory.Select(message => new
        {
            role = message.Role,
            content = message.Content
        }));
        messages.Add(new
        {
            role = "user",
            content = question
        });

        return messages;
    }

    private async Task<string> RunToolLoopAsync(List<object> messages, IReadOnlyList<string> moveTitles, CancellationToken cancellationToken)
    {
        var model = configuration["GROQ_MODEL"] ?? HelperConstants.DefaultModel;
        for (var iteration = 0; iteration < HelperConstants.MaximumToolIterations; iteration++)
        {
            using var payload = JsonSerializer.SerializeToDocument(new
            {
                model,
                temperature = 0.1,
                max_tokens = 400,
                messages,
                tools = MoveHelperToolDefinitions.Create()
            }, JsonOptions);
            using var completion = await groqChatClient.CompleteAsync(payload, cancellationToken);
            var assistantMessage = GetAssistantMessage(completion);

            if (TryGetToolCalls(assistantMessage, out var toolCalls))
            {
                messages.Add(JsonSerializer.Deserialize<JsonElement>(assistantMessage.GetRawText()));
                ExecuteToolCalls(toolCalls, messages, moveTitles);

                continue;
            }

            var answer = GetFinalAnswer(assistantMessage);

            return string.IsNullOrWhiteSpace(answer) ? EmptyAnswerFallback : answer.Trim();
        }

        return EmptyAnswerFallback;
    }

    private static JsonElement GetAssistantMessage(JsonDocument completion)
    {
        return completion.RootElement.GetProperty("choices")[0].GetProperty("message");
    }

    private static bool TryGetToolCalls(JsonElement assistantMessage, out JsonElement toolCalls)
    {
        if (assistantMessage.TryGetProperty("tool_calls", out toolCalls) &&
            toolCalls.ValueKind == JsonValueKind.Array &&
            toolCalls.GetArrayLength() > 0)
        {
            return true;
        }

        toolCalls = default;

        return false;
    }

    private static string GetFinalAnswer(JsonElement assistantMessage)
    {
        if (!assistantMessage.TryGetProperty("content", out var content)) return string.Empty;

        if (content.ValueKind == JsonValueKind.String)
        {
            return content.GetString() ?? string.Empty;
        }

        if (content.ValueKind != JsonValueKind.Array) return string.Empty;

        return string.Join(
            string.Empty,
            content.EnumerateArray()
                .Select(GetTextPart)
                .Where(text => !string.IsNullOrWhiteSpace(text)));
    }

    private static string? GetTextPart(JsonElement part)
    {
        if (part.ValueKind != JsonValueKind.Object ||
            !part.TryGetProperty("type", out var type) ||
            type.ValueKind != JsonValueKind.String ||
            type.GetString() != "text" ||
            !part.TryGetProperty("text", out var text) ||
            text.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        return text.GetString();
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
            });

        }

    }

}
