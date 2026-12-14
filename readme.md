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


## Assumptions

- Matching is case-insensitive: words are normalised to lower case.
- A word can be combined with itself (e.g. `bon + bon => bonbon`).
- If a word can be split in more than one way, every combination is printed.
- Blank lines, surrounding whitespace and duplicate entries are ignored.