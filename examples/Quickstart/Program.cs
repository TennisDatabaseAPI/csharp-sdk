// Yesterday's tennis results, tournament by tournament. Works on the free key.
//
// Run: TENNIS_API_KEY=... dotnet run --project examples/Quickstart
using TennisDatabaseApi;

using var tennis = new TennisClient();

var results = new List<Row>();
await foreach (var m in (await tennis.Matches.YesterdayAsync()).AllAsync())
{
    results.Add(m);
}
foreach (var tournament in results.GroupBy(m => m.Text("tournament.name")))
{
    Console.WriteLine($"\n{tournament.Key}");
    foreach (var m in tournament)
    {
        Console.WriteLine($"  {m.Text("winner.name")} beat {m.Text("loser.name")}  {m.Text("score")}");
    }
}
if (results.Count == 0)
{
    Console.WriteLine("No matches finished yesterday.");
}
