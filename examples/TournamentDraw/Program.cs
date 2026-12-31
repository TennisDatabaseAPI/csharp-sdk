// One season of a tournament, round by round. Needs a paid plan.
//
// Run: TENNIS_API_KEY=... dotnet run --project examples/TournamentDraw -- tn_1d50xrzv 2026
using TennisDatabaseApi;

using var tennis = new TennisClient();

var (id, season) = args.Length > 1 ? (args[0], int.Parse(args[1])) : ("tn_1d50xrzv", 2026);
var draw = (await tennis.Tournaments.DrawAsync(id, season)).Row;
Console.WriteLine($"{draw.Text("tournament.name")} {draw.Int("season")}");
if (draw.Text("champion.name") is { } champion)
{
    Console.WriteLine($"Won by {champion}");
}
foreach (var r in draw.Rows("rounds"))
{
    var matches = r.Rows("matches");
    Console.WriteLine($"\n{(r.Text("round") ?? "round not known").Replace('_', ' ')}: {matches.Count} matches");
    foreach (var m in matches.Take(4))
    {
        Console.WriteLine($"  {m.Text("winner.name")} beat {m.Text("loser.name")}  {m.Text("score")}");
    }
}
