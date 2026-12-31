// Two players' record against each other. Needs a paid plan.
//
// Run: TENNIS_API_KEY=... dotnet run --project examples/HeadToHead -- zverev shelton
using TennisDatabaseApi;

using var tennis = new TennisClient();

var names = args.Length > 1 ? args : ["zverev", "shelton"];
var ids = new List<(string Id, string Name)>();
foreach (var name in names.Take(2))
{
    // Several players share a surname: take the one ranked highest now.
    var found = (await tennis.Players.SearchAsync(name)).Rows.OrderBy(p => p.Int("ranking.current") ?? int.MaxValue).ToList();
    if (found.Count == 0)
    {
        Console.WriteLine($"No player found for {name}");
        return;
    }
    ids.Add((found[0].Text("id")!, found[0].Text("full_name")!));
}

var meetings = await tennis.Players.HeadToHeadAsync(ids[0].Id, ids[1].Id);
var wins = meetings.Meta.Part("wins");
Console.WriteLine($"{ids[0].Name} {wins.Int(ids[0].Id) ?? 0} - {wins.Int(ids[1].Id) ?? 0} {ids[1].Name}\n");
await foreach (var m in meetings.AllAsync())
{
    Console.WriteLine($"{m.Text("date")}  {m.Text("tournament.name")}  {m.Text("winner.name")} {m.Text("score")}");
}
