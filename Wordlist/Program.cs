using Wordlist;

var path = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "wordlist.txt");

if (!File.Exists(path))
{
    Console.Error.WriteLine($"Word list not found: {path}");
    return 1;
}

var finder = new WordCombinationFinder(targetLength: 6);

foreach (var combination in finder.Find(File.ReadLines(path)))
{
    Console.WriteLine(combination);
}

return 0;