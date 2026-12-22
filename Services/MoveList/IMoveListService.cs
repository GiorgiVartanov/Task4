

namespace Task4.Services.MoveList;

public interface IMoveListService
{
    IReadOnlyList<string> AddPair(IReadOnlyList<string> moveTitles);
    IReadOnlyList<string>? RemovePair(IReadOnlyList<string> moveTitles, int moveIndex);

}