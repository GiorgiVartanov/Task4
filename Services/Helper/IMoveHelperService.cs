using Task4.Models.Helper;

namespace Task4.Services.Helper;

public interface IMoveHelperService
{
    Task<string> AskAsync(
        string question,
        IReadOnlyList<string> moveTitles,
        int playerScore,
        int computerScore,
        IReadOnlyList<RecentRound> recentRounds,
        IReadOnlyList<ConversationMessage> history,
        CancellationToken cancellationToken);

}
