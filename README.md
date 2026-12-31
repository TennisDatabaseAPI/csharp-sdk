# Tennis Database API: C# client

The official C# and .NET client for the [Tennis Database API](https://tennisdatabaseapi.com): tennis results back to 1877 for men and women, live scores, fixtures, rankings, Elo, serve and return statistics, point by point, draws, head to head and closing prices.

[Website](https://tennisdatabaseapi.com) · [Documentation](https://tennisdatabaseapi.com/documentation) · [Get a free key](https://tennisdatabaseapi.com/documentation/quick-start) · [Plans](https://tennisdatabaseapi.com/pricing) · [Support](https://tennisdatabaseapi.com/support)

```csharp
using TennisDatabaseApi;

using var tennis = new TennisClient("your key");

await foreach (var match in (await tennis.Matches.YesterdayAsync()).AllAsync())
{
    Console.WriteLine($"{match.Text("winner.name")} beat {match.Text("loser.name")} {match.Text("score")} at {match.Text("tournament.name")}");
}
```

That runs on the free key.

## Contents

- [What the data covers](#what-the-data-covers)
- [Install](#install)
- [Quick start](#quick-start)
- [What the free key opens](#what-the-free-key-opens)
- [Recipes](#recipes): [find a player](#find-a-player) · [head to head](#head-to-head) · [serve and return statistics](#serve-and-return-statistics) · [rankings and Elo](#rankings-and-elo) · [a Grand Slam draw](#a-grand-slam-draw) · [fixtures and live scores](#fixtures-and-live-scores) · [point by point](#point-by-point) · [several calls at once](#several-calls-at-once)
- [Every endpoint](#every-endpoint)
- [Paging](#paging)
- [Errors](#errors)
- [Limits and retries](#limits-and-retries)
- [Settings](#settings)
- [Questions](#questions)

## What the data covers

| | |
|---|---|
| **Results** | More than 2.3 million matches from 1877 to today, from Grand Slams and tour events to challengers and ITF tournaments, singles and doubles |
| **Statistics** | Aces, double faults, first serve, break points, points won on serve and return and more, for the match and each set |
| **Point by point** | Every game in order, with who served, breaks, break points and set points |
| **Players** | Profiles, records by season and surface, titles, and head to head |
| **Rankings** | The lists now and by week, men from 1973 and women from 2003, and an Elo rating before every match |
| **Tournaments** | Every season held, with its matches, draw and champions |
| **Closing prices** | The market's closing and opening prices for matches already played, and how often the favourite won |
| **Now** | Fixtures up to two days ahead, and live scores read every 15 seconds |

Older and lower-level matches have fewer details than recent tour matches. The [coverage page](https://tennisdatabaseapi.com/coverage) counts what is held, season by season.

## Install

In your project's folder, put the client in a folder next to it and add a reference:

```bash
git clone --branch v1.0.0 https://github.com/TennisDatabaseAPI/csharp-sdk ../tennisdatabaseapi
dotnet add reference ../tennisdatabaseapi/src/TennisDatabaseApi/TennisDatabaseApi.csproj
```

.NET 8 or newer. The client uses the standard library and nothing else, so it brings no packages with it.

## Quick start

1. Get a [free key](https://tennisdatabaseapi.com/documentation/quick-start). No card is needed.
2. Set it as `TENNIS_API_KEY`, or pass it to `new TennisClient("your key")`.
3. Ask for something:

```csharp
using TennisDatabaseApi;

using var tennis = new TennisClient();

foreach (var row in (await tennis.Rankings.CurrentAsync("women", limit: 10)).Rows)
{
    Console.WriteLine($"{row.Int("rank"),3} {row.Text("player.name")} {row.Text("elo")}");
}
```

One client is enough for a whole program, and many tasks can use it at once. An answer holds the data, and also tells you about the call. A dot in a name goes inside: `Text("winner.name")`. A field that is missing, or that is not known, is `null`:

```csharp
var player = await tennis.Players.GetAsync("pl_f560sfd7");
Console.WriteLine($"{player.Row.Text("full_name")} won {player.Row.Int("record.all.won")} matches");
Console.WriteLine(player.Meta);                          // paging, and what your plan left out
Console.WriteLine(player.Row.Part("record"));            // any part of it as JSON
Console.WriteLine(tennis.Limits.QuotaRemaining);         // calls left
```

What a call must have goes first. Everything else is a named argument: `surface: "clay", limit: 20`. A day can be text, a `DateOnly` or a `DateTime`.

To read an answer into a type of your own, `full_name` becomes `FullName` by itself:

```csharp
var found = await tennis.Players.SearchAsync("zverev", tour: "men");
foreach (var p in found.As<List<Player>>()!)
{
    Console.WriteLine($"{p.FullName} ({p.Country}) {p.Id}");
}

record Player(string Id, string FullName, string? Country);
```

There are more ready-to-run programs in [`examples/`](examples).

## What the free key opens

26 of the 46 endpoints here, marked **Free** in [the table below](#every-endpoint), at 10 calls a minute and 50 a day. Matches on it run from yesterday to two days ahead. Rankings, Elo, player profiles, titles and champions are open too.

A call your plan does not reach throws `UpgradeRequiredException`, which says which plan opens it. A single field your plan does not include is still there, as `null`, and `Meta.Part("held_back")` says so.

## Recipes

### Find a player

```csharp
foreach (var p in (await tennis.Players.SearchAsync("zverev", tour: "men")).Rows)
{
    Console.WriteLine($"{p.Text("id")} {p.Text("full_name")} {p.Text("country")}");
}
```

Every list and match gives the same `id`, so you only look it up once.

### Head to head

```csharp
var meetings = await tennis.Players.HeadToHeadAsync("pl_f560sfd7", "pl_3vde2gfg");
Console.WriteLine(meetings.Meta.Part("wins"));           // wins of each, by id
await foreach (var m in meetings.AllAsync())
{
    Console.WriteLine($"{m.Text("date")} {m.Text("tournament.name")} {m.Text("winner.name")} {m.Text("score")}");
}
```

### Serve and return statistics

```csharp
// One match, or one set of it
var stats = (await tennis.Matches.StatisticsAsync("mt_9e5aq213")).Row.Part("stats");
Console.WriteLine($"{stats.Text("match.aces.winner")} aces to {stats.Text("match.aces.loser")}");
Console.WriteLine(stats.Part("set_1").Part("break_points_won"));

// A player's season on one surface, beside the opponents
var clay = (await tennis.Players.StatisticsAsync("pl_f560sfd7", season: 2026, surface: "clay")).Row.Part("stats");
Console.WriteLine($"Held serve in {clay.Text("service_games_won.player.pct")}%, opponents in {clay.Text("service_games_won.opponents.pct")}%");

// Season by season
foreach (var s in (await tennis.Players.SeasonStatisticsAsync("pl_f560sfd7", fromSeason: 2024)).Row.Rows("seasons"))
{
    Console.WriteLine($"{s.Int("season")}: {s.Int("matches_played")} matches, {s.Text("stats.aces.player.per_match")} aces a match");
}
```

### Rankings and Elo

```csharp
foreach (var row in (await tennis.Rankings.CurrentAsync("men", limit: 10)).Rows)
{
    Console.WriteLine($"{row.Int("rank"),3} {row.Text("player.name")} {row.Text("elo")}");
}

var then = await tennis.Rankings.OnDateAsync("2015-06-01", "men");      // the list of that week
var clay = await tennis.Rankings.EloAsync("women", surface: "clay");    // the best on clay
Console.WriteLine($"{then.Rows[0].Text("player.name")} led in 2015, {clay.Rows[0].Text("player.name")} leads on clay");

await foreach (var w in (await tennis.Players.RankingsAsync("pl_f560sfd7", from: "2026-01-01")).AllAsync())
{
    Console.WriteLine($"{w.Text("week")} {w.Int("rank")} {w.Text("points")}");
}
```

### A Grand Slam draw

```csharp
var draw = (await tennis.Tournaments.DrawAsync("tn_1d50xrzv", 2026)).Row;      // the men's US Open
foreach (var r in draw.Rows("rounds"))
{
    Console.WriteLine($"{r.Text("round")}: {r.Rows("matches").Count} matches");
}

foreach (var f in (await tennis.Tournaments.ChampionsAsync("tn_1d50xrzv")).Row.Rows("champions").Take(10))
{
    Console.WriteLine($"{f.Int("season")} {f.Text("champion.name")} {f.Text("score")}");
}
```

`tennis.Tournaments.SearchAsync("wimbledon")` finds the ids. The men's and women's events have one each.

### Fixtures and live scores

```csharp
await foreach (var f in (await tennis.Matches.FixturesAsync(tier: "tour")).AllAsync())
{
    Console.WriteLine($"{f.Text("start_time")} {f.Text("player_1.player.name")} v {f.Text("player_2.player.name")}");
}

foreach (var m in (await tennis.Matches.LiveAsync()).Rows)
{
    Console.WriteLine($"{m.Text("id")} {m.Text("score")}, {m.Text("age_seconds")} seconds old");
}

var news = await tennis.Matches.LiveChangesAsync(tour: "men");          // the last 15 minutes
var later = await tennis.Matches.LiveChangesAsync(news.Meta.Text("next_cursor"), tour: "men");   // and only what came after
Console.WriteLine($"{news.Rows.Count} changes, then {later.Rows.Count} more");
```

### Point by point

```csharp
foreach (var g in (await tennis.Matches.PointsAsync("mt_9e5aq213")).Row.Rows("games"))
{
    Console.WriteLine($"Set {g.Int("set")}, game {g.Int("game")}{(g.Bool("break") == true ? ", a break" : "")}");
    // g.Part("points") has the score after each point, and g.Text("server") says who served
}
```

### Several calls at once

One client can answer several tasks at once. When the minute's limit is reached, each waits and tries again:

```csharp
string[] ids = ["pl_f560sfd7", "pl_3vde2gfg"];
var players = await Task.WhenAll(ids.Select(id => tennis.Players.GetAsync(id)));
Console.WriteLine(string.Join(", ", players.Select(p => p.Row.Text("full_name"))));
```

## Every endpoint

Each endpoint links to its own page in the documentation, with every parameter. **Paid** is any paid plan, **Live** a plan with live scores.

### Matches, results and live scores

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Matches.OnDayAsync` | [`GET /v1/matches`](https://tennisdatabaseapi.com/documentation/endpoints/matches) | Every singles match of a day, with scores and closing prices | Free |
| `Matches.YesterdayAsync` | [`GET /v1/results/yesterday`](https://tennisdatabaseapi.com/documentation/endpoints/results-yesterday) | Yesterday's results | Free |
| `Matches.FixturesAsync` | [`GET /v1/fixtures`](https://tennisdatabaseapi.com/documentation/endpoints/fixtures) | Matches under way and up to two days ahead, with start time, rankings and Elo | Free |
| `Matches.LiveAsync` | [`GET /v1/live`](https://tennisdatabaseapi.com/documentation/endpoints/live) | Singles matches in play, read every 15 seconds, and those just finished | Live |
| `Matches.LiveMatchAsync` | [`GET /v1/live/{id}`](https://tennisdatabaseapi.com/documentation/endpoints/live-match) | One match in play, point by point | Live |
| `Matches.LiveStatisticsAsync` | [`GET /v1/live/{id}/statistics`](https://tennisdatabaseapi.com/documentation/endpoints/live-statistics) | Running serve and return figures of a match in play | Live |
| `Matches.LiveChangesAsync` | [`GET /v1/live/changes`](https://tennisdatabaseapi.com/documentation/endpoints/live-changes) | Only what is new in live matches since the last call: each point, game and set | Live |
| `Matches.GetAsync` | [`GET /v1/matches/{id}`](https://tennisdatabaseapi.com/documentation/endpoints/match) | One match in full, with statistics, prices, court, weather and every point | Free |
| `Matches.StatisticsAsync` | [`GET /v1/matches/{id}/statistics`](https://tennisdatabaseapi.com/documentation/endpoints/match-statistics) | Serve and return figures for the match and each set | Free |
| `Matches.PointsAsync` | [`GET /v1/matches/{id}/points`](https://tennisdatabaseapi.com/documentation/endpoints/match-points) | Every game and point, with who served and who broke | Free |
| `Matches.PricesAsync` | [`GET /v1/matches/{id}/odds`](https://tennisdatabaseapi.com/documentation/endpoints/match-odds) | Closing and opening prices, and the games, sets and score markets | Free |
| `Matches.PriceMovesAsync` | [`GET /v1/matches/{id}/moves`](https://tennisdatabaseapi.com/documentation/endpoints/match-moves) | Each change of the match price before the start, timed | Free |

### Players

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Players.SearchAsync` | [`GET /v1/players`](https://tennisdatabaseapi.com/documentation/endpoints/players) | Find players by at least 3 letters of a name | Free |
| `Players.GetAsync` | [`GET /v1/players/{id}`](https://tennisdatabaseapi.com/documentation/endpoints/player) | A player's profile, with wins and losses by surface | Free |
| `Players.MatchesAsync` | [`GET /v1/players/{id}/matches`](https://tennisdatabaseapi.com/documentation/endpoints/player-matches) | A player's matches, newest first | Paid |
| `Players.SeasonsAsync` | [`GET /v1/players/{id}/seasons`](https://tennisdatabaseapi.com/documentation/endpoints/player-seasons) | Won and lost by season, and by surface within each | Free |
| `Players.StatisticsAsync` | [`GET /v1/players/{id}/statistics`](https://tennisdatabaseapi.com/documentation/endpoints/player-statistics) | Serve and return figures over many matches, beside those of the opponents | Paid |
| `Players.SeasonStatisticsAsync` | [`GET /v1/players/{id}/statistics/seasons`](https://tennisdatabaseapi.com/documentation/endpoints/player-statistics-seasons) | Serve and return figures season by season, beside those of the opponents | Paid |
| `Players.TitlesAsync` | [`GET /v1/players/{id}/titles`](https://tennisdatabaseapi.com/documentation/endpoints/player-titles) | Every final won and lost, by level | Free |
| `Players.RankingsAsync` | [`GET /v1/players/{id}/rankings`](https://tennisdatabaseapi.com/documentation/endpoints/player-rankings) | Ranking and points week by week, newest first | Paid |
| `Players.EloAsync` | [`GET /v1/players/{id}/elo`](https://tennisdatabaseapi.com/documentation/endpoints/player-elo) | The Elo rating now, and before every match | Paid |
| `Players.HeadToHeadAsync` | [`GET /v1/h2h/{a}/{b}`](https://tennisdatabaseapi.com/documentation/endpoints/h2h) | Every meeting of two players | Paid |
| `Players.HeadToHeadStatisticsAsync` | [`GET /v1/h2h/{a}/{b}/statistics`](https://tennisdatabaseapi.com/documentation/endpoints/h2h-statistics) | Two players' serve and return figures over their matches against each other | Paid |

### Rankings and Elo

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Rankings.CurrentAsync` | [`GET /v1/rankings`](https://tennisdatabaseapi.com/documentation/endpoints/rankings) | The singles rankings now, with each player's highest ranking and Elo | Free |
| `Rankings.OnDateAsync` | [`GET /v1/rankings/{date}`](https://tennisdatabaseapi.com/documentation/endpoints/rankings-date) | The list of the week of a date, men from 1973 and women from 2003 | Paid |
| `Rankings.EloAsync` | [`GET /v1/elo`](https://tennisdatabaseapi.com/documentation/endpoints/elo) | The players Elo rates highest, overall or on one surface | Free |

### Tournaments

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Tournaments.SearchAsync` | [`GET /v1/tournaments`](https://tennisdatabaseapi.com/documentation/endpoints/tournaments) | Tournaments by name, tour or tier | Free |
| `Tournaments.GetAsync` | [`GET /v1/tournaments/{id}`](https://tennisdatabaseapi.com/documentation/endpoints/tournament) | A tournament and every season held | Free |
| `Tournaments.ChampionsAsync` | [`GET /v1/tournaments/{id}/champions`](https://tennisdatabaseapi.com/documentation/endpoints/tournament-champions) | The final of every season, and who has won it most | Free |
| `Tournaments.SeasonAsync` | [`GET /v1/tournaments/{id}/{season}`](https://tennisdatabaseapi.com/documentation/endpoints/tournament-season) | Every match of one season | Paid |
| `Tournaments.DrawAsync` | [`GET /v1/tournaments/{id}/{season}/draw`](https://tennisdatabaseapi.com/documentation/endpoints/tournament-draw) | One season round by round, with seeds and entry | Paid |
| `Tournaments.CalendarAsync` | [`GET /v1/calendar`](https://tennisdatabaseapi.com/documentation/endpoints/calendar) | The events played in the week of a date, this week when left out | Free |

### Doubles

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Doubles.OnDayAsync` | [`GET /v1/doubles`](https://tennisdatabaseapi.com/documentation/endpoints/doubles) | Every doubles match of a day, yesterday when left out, with both pairs and the score | Paid |
| `Doubles.StatisticsAsync` | [`GET /v1/doubles/matches/{id}/statistics`](https://tennisdatabaseapi.com/documentation/endpoints/doubles-statistics) | Each pair's serve and return figures, where the match has them | Paid |
| `Doubles.PointsAsync` | [`GET /v1/doubles/matches/{id}/points`](https://tennisdatabaseapi.com/documentation/endpoints/doubles-points) | Every game and point, where the match has them | Paid |
| `Doubles.PairAsync` | [`GET /v1/doubles/pairs/{id}`](https://tennisdatabaseapi.com/documentation/endpoints/doubles-pair) | A pair's record together | Paid |

### Closing prices

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Markets.AccuracyAsync` | [`GET /v1/markets/accuracy`](https://tennisdatabaseapi.com/documentation/endpoints/markets-accuracy) | How often the closing favourite won, by price, level, surface and season | Free |
| `Markets.UpsetsAsync` | [`GET /v1/markets/upsets`](https://tennisdatabaseapi.com/documentation/endpoints/markets-upsets) | The biggest upsets at Grand Slam and tour level, by closing price | Free |
| `Markets.MarginsAsync` | [`GET /v1/markets/margins`](https://tennisdatabaseapi.com/documentation/endpoints/markets-margins) | Each bookmaker's average margin since the start of last year | Paid |

### Records

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Records.AllTimeAsync` | [`GET /v1/records`](https://tennisdatabaseapi.com/documentation/endpoints/records) | The most matches won and the most titles, all time | Free |
| `Records.SeasonAsync` | [`GET /v1/records/{season}`](https://tennisdatabaseapi.com/documentation/endpoints/records-season) | The most matches won and the most titles in one season | Free |

### Search and coverage

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Database.SearchAsync` | [`GET /v1/search`](https://tennisdatabaseapi.com/documentation/endpoints/search) | Players and tournaments together, by at least 2 letters of a name | Free |
| `Database.CoverageAsync` | [`GET /v1/meta/coverage`](https://tennisdatabaseapi.com/documentation/endpoints/coverage) | What is held, season by season | Free |
| `Database.FreshnessAsync` | [`GET /v1/freshness`](https://tennisdatabaseapi.com/documentation/endpoints/freshness) | The newest day held of each kind of data | Free |
| `Database.ChangesAsync` | [`GET /v1/changes`](https://tennisdatabaseapi.com/documentation/endpoints/changes) | Which matches were added, corrected or removed since a time | Paid |

### Your key

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Account.UsageAsync` | [`GET /v1/usage`](https://tennisdatabaseapi.com/documentation/endpoints/usage) | Your plan, calls used, limits and the dates it reads | Free |

## Paging

Lists come a page at a time, up to 50 rows each. `Rows` gives the page you have. `AllAsync` goes through every page, each asked for as it is reached, and `TakeAsync` gives the first so many:

```csharp
var matches = await tennis.Players.MatchesAsync("pl_f560sfd7");
Console.WriteLine(matches.Rows.Count);                   // this page
Console.WriteLine((await matches.TakeAsync(100)).Count); // the last 100 matches

await foreach (var m in matches.AllAsync())              // every match
{
    Console.WriteLine($"{m.Text("date")} {m.Text("tournament.name")}");
}
```

Each page is one call.

## Errors

Every exception extends `TennisApiException`. Those the API sends are also an `ApiException`, with `Status`, `Code` and everything the API said in `Details`, a link that explains it included.

| Exception | When |
|---|---|
| `AuthenticationException` | No key, or one the API does not know |
| `UpgradeRequiredException` | The endpoint or the dates are on a bigger plan, which `PlanNeeded` names |
| `NotFoundException` | No such player, match, tournament or pair |
| `InvalidRequestException` | A parameter is missing, malformed or unknown; the message names it |
| `RateLimitException` | Too many calls this minute, and the retries ran out |
| `QuotaExceededException` | The day's or month's calls are spent |
| `ServerException` | Something went wrong on the API's side |
| `NoAnswerException` | No answer came back |

```csharp
try
{
    var match = await tennis.Matches.GetAsync("mt_9e5aq213");
    Console.WriteLine(match.Row.Text("winner.name"));
}
catch (NotFoundException)
{
    Console.WriteLine("No such match");
}
catch (UpgradeRequiredException e)
{
    Console.WriteLine($"{e.Message} Plan needed: {e.PlanNeeded}");
}
catch (TennisApiException e)
{
    Console.WriteLine($"Try again later: {e.Message}");      // anything else, a lost connection included
}
```

The API's own list is on the [errors page](https://tennisdatabaseapi.com/documentation/errors).

## Limits and retries

- Over the minute's limit, the client waits as long as the API asks, then tries again.
- Server errors and lost connections are tried twice more, with a growing wait.
- A spent quota, a bad request or a missing plan is thrown at once.
- `tennis.Limits` holds the limits from the last answer, and `tennis.Account.UsageAsync()` reads them in full without counting as a call.

The limits for each plan are on the [plans page](https://tennisdatabaseapi.com/pricing).

## Settings

```csharp
var patient = new TennisClient(options: new TennisClientOptions
{
    Timeout = TimeSpan.FromSeconds(30),            // for one call
    MaxRetries = 2,
    MaxRetryDelay = TimeSpan.FromMinutes(1),       // a longer wait is an exception instead
    Handler = null,                                // your own HttpMessageHandler, for a proxy
});
Console.WriteLine(patient);
```

Any path can also be asked for directly:

```csharp
var seasons = await tennis.GetAsync("/v1/players/{id}/seasons", new Dictionary<string, object?> { ["id"] = "pl_f560sfd7" });
Console.WriteLine($"{seasons.Row.Rows("seasons").Count} seasons");
```

## Questions

**Is there a free tennis API?** Yes. A [free key](https://tennisdatabaseapi.com/documentation/quick-start) reads yesterday's results, the next two days' fixtures, the rankings, player profiles and champions, with no card.

**Does it have live tennis scores?** Yes, on the plans with live scores, through `tennis.Matches.LiveAsync()`. Each match says how many seconds old its score is.

**Does it cover the men's and the women's game?** Both, from Grand Slams to ITF events. Most calls take `tour: "men"` or `tour: "women"`.

**How far back do results go?** To the first Wimbledon in 1877. Matches with full statistics run mostly from 1991 for men and from 2017 for women.

**Which fields does an answer have?** Each call's page in the [documentation](https://tennisdatabaseapi.com/documentation) shows a real answer. Read it with `Text`, `Int`, `Number` and `Bool`, or into a type of your own with `As`.

**Does it work in ASP.NET, Blazor and Unity?** It fits any program on .NET 8 or newer, so ASP.NET and Blazor on the server, yes. Register one client: `services.AddSingleton(new TennisClient())`. In Blazor WebAssembly the key would reach every visitor, so ask from the server there. Unity does not run .NET 8.

**Is there a client for another language?** Yes: [Python](https://github.com/TennisDatabaseAPI/python-sdk), [JavaScript](https://github.com/TennisDatabaseAPI/javascript-sdk), [PHP](https://github.com/TennisDatabaseAPI/php-sdk) and [R](https://github.com/TennisDatabaseAPI/r-sdk).

**Can an AI assistant use it?** Yes. The API has its own [MCP server](https://tennisdatabaseapi.com/documentation/mcp) for Claude and other assistants.

**Something is wrong or missing.** For the data or your account, use the [support page](https://tennisdatabaseapi.com/support). For this client, open an [issue](https://github.com/TennisDatabaseAPI/csharp-sdk/issues).

## Licence

The code is MIT licensed, see [LICENSE](LICENSE). The data is under the [API's terms](https://tennisdatabaseapi.com/terms).
