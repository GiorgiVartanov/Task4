

namespace Task4.Services.MoveList;

public interface IMoveListValidator
{
    string? Validate(IReadOnlyList<string>? moveTitles);

}