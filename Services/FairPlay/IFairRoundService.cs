using Task4.Models.Responses;

namespace Task4.Services.FairPlay;

public interface IFairRoundService
{
    StartRoundResponse Start(IReadOnlyList<string> moveTitles);
    RevealRoundResponse? Reveal(string roundId, int playerMoveIndex);

}