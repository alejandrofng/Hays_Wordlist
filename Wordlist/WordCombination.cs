namespace Wordlist;

public sealed record WordCombination(string Left, string Right)
{
    public string Word => Left + Right;
    public override string ToString() => $"{Left} + {Right} => {Word}";
}