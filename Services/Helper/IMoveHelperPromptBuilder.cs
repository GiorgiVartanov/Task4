

namespace Task4.Services.Helper;

public interface IMoveHelperPromptBuilder
{
    string Build(IReadOnlyList<string> moveTitles);

}