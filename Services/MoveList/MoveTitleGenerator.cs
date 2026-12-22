using Task4.Constants;

namespace Task4.Services.MoveList;

public sealed class MoveTitleGenerator(Random randomGenerator) : IMoveTitleGenerator
{
    private static readonly string[] SingleWordNames =
        RandomMoveNames.Descriptors.Concat(RandomMoveNames.Actions).ToArray();

    public string Pick(IReadOnlyList<string> currentTitles)
    {
        var usedTitles = new HashSet<string>(
            currentTitles.Select(title => title.Trim()),
            StringComparer.OrdinalIgnoreCase);

        foreach (var candidatePool in GetCandidatePools())
        {
            var availableTitles = candidatePool
                .Where(title => !usedTitles.Contains(title))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (availableTitles.Length > 0)
                return availableTitles[randomGenerator.Next(availableTitles.Length)];
        }

        return CreateExtendedUniqueTitle(usedTitles);
    }

    private static IEnumerable<IEnumerable<string>> GetCandidatePools()
    {
        yield return SingleWordNames;
        yield return GetTwoWordNames().ToArray();
        yield return GetThreeWordNames().ToArray();
        yield return GetPrefixedNames().ToArray();
    }

    private static IEnumerable<string> GetTwoWordNames()
    {
        foreach (var descriptor in RandomMoveNames.Descriptors)
        foreach (var action in RandomMoveNames.Actions)
            yield return $"{descriptor} {action}";

        foreach (var firstDescriptor in RandomMoveNames.Descriptors)
        foreach (var secondDescriptor in RandomMoveNames.Descriptors)
        {
            if (firstDescriptor == secondDescriptor)
                continue;

            yield return $"{firstDescriptor} {secondDescriptor}";
        }
    }

    private static IEnumerable<string> GetThreeWordNames()
    {
        foreach (var firstDescriptor in RandomMoveNames.Descriptors)
        foreach (var secondDescriptor in RandomMoveNames.Descriptors)
        foreach (var action in RandomMoveNames.Actions)
        {
            if (firstDescriptor == secondDescriptor)
                continue;

            yield return $"{firstDescriptor} {secondDescriptor} {action}";
        }
    }

    private static IEnumerable<string> GetPrefixedNames()
    {
        foreach (var prefix in RandomMoveNames.Prefixes)
        foreach (var baseName in GetBaseNames())
        {
            var title = $"{prefix} {baseName}";

            if (title.Length <= GameConstants.MoveTitleMaxLength)
                yield return title;
        }
    }

    private static IEnumerable<string> GetBaseNames()
    {
        foreach (var name in SingleWordNames)
            yield return name;

        foreach (var name in GetTwoWordNames())
            yield return name;

        foreach (var name in GetThreeWordNames())
            yield return name;
    }

    private static string CreateExtendedUniqueTitle(HashSet<string> usedTitles)
    {
        var prefixCount = RandomMoveNames.Prefixes.Count;
        var wordCount = SingleWordNames.Length;

        for (var suffix = 2; ; suffix++)
        for (var wordIndex = 0; wordIndex < wordCount; wordIndex++)
        for (var prefixIndex = 0; prefixIndex < prefixCount; prefixIndex++)
        {
            var prefix = RandomMoveNames.Prefixes[prefixIndex];
            var word = SingleWordNames[wordIndex];
            var title = $"{prefix} {word} {suffix}";

            if (!usedTitles.Contains(title))
                return title;
        }
    }
}