namespace Task4.Services.MoveList;

public interface IMoveTitleGenerator
{
    string Pick(IReadOnlyList<string> currentTitles);
}