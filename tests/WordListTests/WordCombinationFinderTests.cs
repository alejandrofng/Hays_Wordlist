namespace Wordlist.Tests;

public class WordCombinationFinderTests
{
    private readonly WordCombinationFinder _finder = new();

    [Fact]
    public void Find_TwoWordsFormSixLetterWord_ReturnsCombination()
    {
        var result = _finder.Find(["al", "bums", "albums"]).ToList();

        Assert.Equal([new WordCombination("al", "bums")], result);
    }

    [Fact]
    public void Find_WordNotSixLetters_IsIgnored()
    {
        var result = _finder.Find(["al", "bum", "album"]);

        Assert.Empty(result);
    }

    [Fact]
    public void Find_OnePartMissing_ReturnsNothing()
    {
        var result = _finder.Find(["al", "albums"]);

        Assert.Empty(result);
    }

    [Fact]
    public void Find_DifferentCase_MatchesIgnoringCase()
    {
        var result = _finder.Find(["Al", "BUMS", "albums"]).ToList();

        Assert.Equal([new WordCombination("al", "bums")], result);
    }

    [Fact]
    public void Find_WordCombinedWithItself_ReturnsCombination()
    {
        var result = _finder.Find(["bon", "bonbon"]).ToList();

        Assert.Equal([new WordCombination("bon", "bon")], result);
    }
}