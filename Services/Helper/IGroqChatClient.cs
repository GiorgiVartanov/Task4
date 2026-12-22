using System.Text.Json;

namespace Task4.Services.Helper;

public interface IGroqChatClient
{
    Task<JsonDocument> CompleteAsync(JsonDocument payload, CancellationToken cancellationToken);

}