using Task4.Models.Rounds;

namespace Task4.Services.Rules;

public interface IGameRulesService
{
    RoundOutcome GetOutcome(int playerMoveIndex, int computerMoveIndex, int moveCount);
    IReadOnlyList<string> GetBeatenTitles(int moveIndex, IReadOnlyList<string> moveTitles);

}