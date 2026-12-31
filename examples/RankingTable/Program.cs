// The top of the singles rankings, with Elo beside it. Works on the free key.
//
// Run: TENNIS_API_KEY=... dotnet run --project examples/RankingTable -- women
using TennisDatabaseApi;

using var tennis = new TennisClient();

var tour = args.Length > 0 ? args[0] : "men";
var table = await tennis.Rankings.CurrentAsync(tour, limit: 20);
Console.WriteLine($"{tour}\n");
foreach (var row in table.Rows)
{
    Console.WriteLine($"{row.Int("rank"),3}  {row.Text("player.name"),-26} highest {row.Text("highest") ?? "-"}, Elo {row.Text("elo") ?? "-"}");
}
