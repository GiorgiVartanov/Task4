using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Task4.Services.Helper;

public sealed class GroqChatClient(HttpClient httpClient, IConfiguration configuration) : IGroqChatClient
{
    public async Task<JsonDocument> CompleteAsync(JsonDocument payload, CancellationToken cancellationToken)
    {
        var apiKey = configuration["GROQ_API_KEY"];
        var apiUrl = configuration["GROQ_API_URL"];
        if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(apiUrl)) throw new InvalidOperationException("Helper is not configured.");
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(apiUrl, UriKind.Absolute));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Content = new StringContent(payload.RootElement.GetRawText(), Encoding.UTF8, "application/json");
        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode) throw new HttpRequestException("The helper service is unavailable.");
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        return JsonDocument.Parse(responseContent);
    }

}