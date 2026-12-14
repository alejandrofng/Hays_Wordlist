namespace Wordlist;

public sealed class WordCombinationFinder(int targetLength = 6)
{
    public IEnumerable<WordCombination> Find(IEnumerable<string> words)
    {
        var distinct = words
            .Select(w => w.Trim().ToLowerInvariant())
            .Where(w => w.Length > 0)
            .ToHashSet();

        var parts = distinct.Where(w => w.Length < targetLength).ToHashSet();

        foreach (var word in distinct.Where(w => w.Length == targetLength).Order())
        {
            for (var split = 1; split < targetLength; split++)
            {
                var left = word[..split];
                var right = word[split..];
                if (parts.Contains(left) && parts.Contains(right))
                {
                    yield return new WordCombination(left, right);
                }
            }
        }
    }
}