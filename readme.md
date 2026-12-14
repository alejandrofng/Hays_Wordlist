# Wordlist

Console application that prints all 6-letter words from a word list that can be
built by concatenating two other words from the same list.

## How to run

Requirements: .NET 10 SDK.

```bash
dotnet run --project src/Wordlist                    # uses the bundled wordlist.txt
dotnet run --project src/Wordlist -- path/to/list.txt
dotnet test
```

## Design
- `WordCombinationFinder`: finds the combinations. It receives the words as an `IEnumerable<string>`,
  so it doesn't depend on files and is unit-tested with in-memory lists. The target length is
  configurable (6 by default).
- `WordCombination`: a combination (left + right) and its output format.
- `Program`: reads the file and prints the results.

## Assumptions

- Matching is case-insensitive: words are normalised to lower case.
- A word can be combined with itself (e.g. `bon + bon => bonbon`).
- If a word can be split in more than one way, every combination is printed.
- Blank lines, surrounding whitespace and duplicate entries are ignored.

## Testing

Unit tests cover the combination logic with in-memory lists: a valid combination, words of
other lengths, a missing part, case-insensitivity and a word combined with itself.