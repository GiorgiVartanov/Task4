using Task4.Models.Helper;

namespace Task4.Models.Requests;

public sealed record AskHelperRequest(
    string? Question,
    IReadOnlyList<string>? MoveTitles,
    IReadOnlyList<ConversationMessage>? ConversationHistory,
    int PlayerScore,
    int ComputerScore,
    IReadOnlyList<RecentRound>? RecentRounds);
