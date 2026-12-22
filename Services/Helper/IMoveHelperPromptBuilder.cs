using Task4.Models.Helper;

namespace Task4.Services.Helper;

public interface IMoveHelperPromptBuilder
{
    string Build(
        IReadOnlyList<string> moveTitles,
        int playerScore,
        int computerScore,
        IReadOnlyList<RecentRound> recentRounds);

}
