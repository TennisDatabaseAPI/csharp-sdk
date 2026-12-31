namespace TennisDatabaseApi;

/// <summary>Results, fixtures, live scores and everything held about one match.</summary>
public sealed class MatchesCalls
{
    private readonly TennisClient _client;

    internal MatchesCalls(TennisClient client) => _client = client;

    /// <summary><c>GET /v1/matches</c>: every singles match of a day, with scores and closing prices. <c>date</c> can also be <c>today</c> or <c>yesterday</c>, and is today when left out. <c>from</c> and <c>to</c> read a range instead, up to 366 days. Free key.</summary>
    /// <param name="date">A day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="tour">Men or women.</param>
    /// <param name="tier">The level: slam, tour, challenger, itf, utr, team or other.</param>
    /// <param name="tournament">A tournament id.</param>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="hasPoints">True for matches held point by point only.</param>
    /// <param name="hasStatistics">True for matches with statistics only.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> OnDayAsync(Day? date = null, string? tour = null, string? tier = null, string? tournament = null, Day? from = null, Day? to = null, bool? hasPoints = null, bool? hasStatistics = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/matches", new Dictionary<string, object?> { ["date"] = date, ["tour"] = tour, ["tier"] = tier, ["tournament"] = tournament, ["from"] = from, ["to"] = to, ["has_points"] = hasPoints, ["has_statistics"] = hasStatistics, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/results/yesterday</c>: yesterday's results. Free key.</summary>
    /// <param name="tour">Men or women.</param>
    /// <param name="tier">The level: slam, tour, challenger, itf, utr, team or other.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> YesterdayAsync(string? tour = null, string? tier = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/results/yesterday", new Dictionary<string, object?> { ["tour"] = tour, ["tier"] = tier, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/fixtures</c>: matches under way and up to two days ahead, with start time, rankings and Elo. <c>include</c> is <c>bookmakers</c>, <c>markets</c> or both with a comma between. Free key.</summary>
    /// <param name="tour">Men or women.</param>
    /// <param name="tier">The level: slam, tour, challenger, itf, utr, team or other.</param>
    /// <param name="tournament">A tournament id.</param>
    /// <param name="player">A player id.</param>
    /// <param name="include">Bookmakers, markets, or both as bookmakers,markets.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FixturesAsync(string? tour = null, string? tier = null, string? tournament = null, string? player = null, string? include = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/fixtures", new Dictionary<string, object?> { ["tour"] = tour, ["tier"] = tier, ["tournament"] = tournament, ["player"] = player, ["include"] = include, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/live</c>: singles matches in play, read every 15 seconds, and those just finished. <c>status</c> is <c>live</c> or <c>finished</c>.</summary>
    /// <param name="tour">Men or women.</param>
    /// <param name="tier">The level: slam, tour, challenger, itf, utr, team or other.</param>
    /// <param name="tournament">A tournament id.</param>
    /// <param name="status">Keep to matches with this status.</param>
    /// <param name="player">A player id.</param>
    /// <param name="matchId">A match id, such as mt_9e5aq213.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> LiveAsync(string? tour = null, string? tier = null, string? tournament = null, string? status = null, string? player = null, string? matchId = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/live", new Dictionary<string, object?> { ["tour"] = tour, ["tier"] = tier, ["tournament"] = tournament, ["status"] = status, ["player"] = player, ["match_id"] = matchId, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/live/{id}</c>: one match in play, point by point. The id starts with <c>lv_</c> and comes from <c>LiveAsync</c>.</summary>
    /// <param name="id">The lv_ id of a match in play.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> LiveMatchAsync(string id, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/live/{id}", new Dictionary<string, object?> { ["id"] = id }, cancel);

    /// <summary><c>GET /v1/live/{id}/statistics</c>: running serve and return figures of a match in play. <c>period</c> is <c>match</c>, <c>set_1</c> to <c>set_5</c> or <c>current_set</c>.</summary>
    /// <param name="id">The lv_ id of a match in play.</param>
    /// <param name="period">Match, set_1 to set_5, or current_set.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> LiveStatisticsAsync(string id, string? period = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/live/{id}/statistics", new Dictionary<string, object?> { ["id"] = id, ["period"] = period }, cancel);

    /// <summary><c>GET /v1/live/changes</c>: only what is new in live matches: each point, game and set. Pass the last answer's <c>Meta.Text("next_cursor")</c> as <c>since</c> to get what came after it.</summary>
    /// <param name="since">The cursor of the last answer, for only what came after it.</param>
    /// <param name="match">A match id.</param>
    /// <param name="player">A player id.</param>
    /// <param name="tour">Men or women.</param>
    /// <param name="tier">The level: slam, tour, challenger, itf, utr, team or other.</param>
    /// <param name="perPage">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> LiveChangesAsync(string? since = null, string? match = null, string? player = null, string? tour = null, string? tier = null, int? perPage = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/live/changes", new Dictionary<string, object?> { ["since"] = since, ["match"] = match, ["player"] = player, ["tour"] = tour, ["tier"] = tier, ["per_page"] = perPage }, cancel);

    /// <summary><c>GET /v1/matches/{id}</c>: one match in full, with statistics, prices, court, weather and every point. Free key.</summary>
    /// <param name="id">A match id, such as mt_9e5aq213.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string id, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/matches/{id}", new Dictionary<string, object?> { ["id"] = id }, cancel);

    /// <summary><c>GET /v1/matches/{id}/statistics</c>: serve and return figures for the match and each set. Free key.</summary>
    /// <param name="id">A match id, such as mt_9e5aq213.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatisticsAsync(string id, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/matches/{id}/statistics", new Dictionary<string, object?> { ["id"] = id }, cancel);

    /// <summary><c>GET /v1/matches/{id}/points</c>: every game and point, with who served and who broke. Free key.</summary>
    /// <param name="id">A match id, such as mt_9e5aq213.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PointsAsync(string id, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/matches/{id}/points", new Dictionary<string, object?> { ["id"] = id }, cancel);

    /// <summary><c>GET /v1/matches/{id}/odds</c>: closing and opening prices, and the games, sets and score markets. Free key.</summary>
    /// <param name="id">A match id, such as mt_9e5aq213.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PricesAsync(string id, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/matches/{id}/odds", new Dictionary<string, object?> { ["id"] = id }, cancel);

    /// <summary><c>GET /v1/matches/{id}/moves</c>: each change of the match price before the start, timed. Free key.</summary>
    /// <param name="id">A match id, such as mt_9e5aq213.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PriceMovesAsync(string id, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/matches/{id}/moves", new Dictionary<string, object?> { ["id"] = id }, cancel);
}

/// <summary>Players: search, profiles, results, statistics, titles, rankings and head to head.</summary>
public sealed class PlayersCalls
{
    private readonly TennisClient _client;

    internal PlayersCalls(TennisClient client) => _client = client;

    /// <summary><c>GET /v1/players</c>: find players by at least 3 letters of a name. Free key.</summary>
    /// <param name="search">Part of a name.</param>
    /// <param name="tour">Men or women.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(string search, string? tour = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players", new Dictionary<string, object?> { ["search"] = search, ["tour"] = tour, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/players/{id}</c>: a player's profile, with wins and losses by surface. Free key.</summary>
    /// <param name="id">A player id, such as pl_f560sfd7.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string id, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{id}", new Dictionary<string, object?> { ["id"] = id }, cancel);

    /// <summary><c>GET /v1/players/{id}/matches</c>: a player's matches, newest first. <c>result</c> is <c>won</c> or <c>lost</c>, and <c>opponentRankMax: 10</c> keeps to opponents ranked in the top ten that day.</summary>
    /// <param name="id">A player id, such as pl_f560sfd7.</param>
    /// <param name="season">A year, such as 2026.</param>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="surface">Hard, clay, grass or carpet.</param>
    /// <param name="tier">The level: slam, tour, challenger, itf, utr, team or other.</param>
    /// <param name="round">A round, such as final.</param>
    /// <param name="opponent">A player id.</param>
    /// <param name="opponentRankMax">Keep to opponents ranked this high or higher that day.</param>
    /// <param name="result">Won or lost.</param>
    /// <param name="status">Keep to matches with this status.</param>
    /// <param name="hasPoints">True for matches held point by point only.</param>
    /// <param name="hasStatistics">True for matches with statistics only.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> MatchesAsync(string id, int? season = null, Day? from = null, Day? to = null, string? surface = null, string? tier = null, string? round = null, string? opponent = null, int? opponentRankMax = null, string? result = null, string? status = null, bool? hasPoints = null, bool? hasStatistics = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{id}/matches", new Dictionary<string, object?> { ["id"] = id, ["season"] = season, ["from"] = from, ["to"] = to, ["surface"] = surface, ["tier"] = tier, ["round"] = round, ["opponent"] = opponent, ["opponent_rank_max"] = opponentRankMax, ["result"] = result, ["status"] = status, ["has_points"] = hasPoints, ["has_statistics"] = hasStatistics, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/players/{id}/seasons</c>: won and lost by season, and by surface within each. Free key.</summary>
    /// <param name="id">A player id, such as pl_f560sfd7.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SeasonsAsync(string id, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{id}/seasons", new Dictionary<string, object?> { ["id"] = id }, cancel);

    /// <summary><c>GET /v1/players/{id}/statistics</c>: serve and return figures over many matches, beside those of the opponents. <c>surface</c> is <c>hard</c>, <c>clay</c>, <c>grass</c> or <c>carpet</c>. <c>lastN</c> keeps to the latest matches, and <c>beforeMatch</c> to those completed before one started.</summary>
    /// <param name="id">A player id, such as pl_f560sfd7.</param>
    /// <param name="season">A year, such as 2026.</param>
    /// <param name="surface">Hard, clay, grass or carpet.</param>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="tier">The level: slam, tour, challenger, itf, utr, team or other.</param>
    /// <param name="round">A round, such as final.</param>
    /// <param name="opponent">A player id.</param>
    /// <param name="opponentRankMax">Keep to opponents ranked this high or higher that day.</param>
    /// <param name="result">Won or lost.</param>
    /// <param name="status">Keep to matches with this status.</param>
    /// <param name="beforeMatch">A match id: only matches completed before it started.</param>
    /// <param name="lastN">Keep to this many of the latest matches.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatisticsAsync(string id, int? season = null, string? surface = null, Day? from = null, Day? to = null, string? tier = null, string? round = null, string? opponent = null, int? opponentRankMax = null, string? result = null, string? status = null, string? beforeMatch = null, int? lastN = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{id}/statistics", new Dictionary<string, object?> { ["id"] = id, ["season"] = season, ["surface"] = surface, ["from"] = from, ["to"] = to, ["tier"] = tier, ["round"] = round, ["opponent"] = opponent, ["opponent_rank_max"] = opponentRankMax, ["result"] = result, ["status"] = status, ["before_match"] = beforeMatch, ["last_n"] = lastN }, cancel);

    /// <summary><c>GET /v1/players/{id}/statistics/seasons</c>: serve and return figures season by season, beside those of the opponents.</summary>
    /// <param name="id">A player id, such as pl_f560sfd7.</param>
    /// <param name="fromSeason">The first year.</param>
    /// <param name="toSeason">The last year.</param>
    /// <param name="surface">Hard, clay, grass or carpet.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SeasonStatisticsAsync(string id, int? fromSeason = null, int? toSeason = null, string? surface = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{id}/statistics/seasons", new Dictionary<string, object?> { ["id"] = id, ["from_season"] = fromSeason, ["to_season"] = toSeason, ["surface"] = surface }, cancel);

    /// <summary><c>GET /v1/players/{id}/titles</c>: every final won and lost, by level. Free key.</summary>
    /// <param name="id">A player id, such as pl_f560sfd7.</param>
    /// <param name="tier">The level: slam, tour, challenger, itf, utr, team or other.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> TitlesAsync(string id, string? tier = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{id}/titles", new Dictionary<string, object?> { ["id"] = id, ["tier"] = tier }, cancel);

    /// <summary><c>GET /v1/players/{id}/rankings</c>: ranking and points week by week, newest first. <c>AllAsync()</c> goes through the weeks.</summary>
    /// <param name="id">A player id, such as pl_f560sfd7.</param>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> RankingsAsync(string id, Day? from = null, Day? to = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{id}/rankings", new Dictionary<string, object?> { ["id"] = id, ["from"] = from, ["to"] = to, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/players/{id}/elo</c>: the Elo rating now, and before every match. <c>AllAsync()</c> goes through the matches.</summary>
    /// <param name="id">A player id, such as pl_f560sfd7.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> EloAsync(string id, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{id}/elo", new Dictionary<string, object?> { ["id"] = id, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/h2h/{a}/{b}</c>: every meeting of two players. <c>Meta.Part("wins")</c> has the count for each.</summary>
    /// <param name="a">A player id, such as pl_f560sfd7.</param>
    /// <param name="b">The other player's id.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> HeadToHeadAsync(string a, string b, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/h2h/{a}/{b}", new Dictionary<string, object?> { ["a"] = a, ["b"] = b, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/h2h/{a}/{b}/statistics</c>: two players' serve and return figures added up over their matches against each other.</summary>
    /// <param name="a">A player id, such as pl_f560sfd7.</param>
    /// <param name="b">The other player's id.</param>
    /// <param name="surface">Hard, clay, grass or carpet.</param>
    /// <param name="season">A year, such as 2026.</param>
    /// <param name="tier">The level: slam, tour, challenger, itf, utr, team or other.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> HeadToHeadStatisticsAsync(string a, string b, string? surface = null, int? season = null, string? tier = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/h2h/{a}/{b}/statistics", new Dictionary<string, object?> { ["a"] = a, ["b"] = b, ["surface"] = surface, ["season"] = season, ["tier"] = tier }, cancel);
}

/// <summary>The ranking lists, now and on any date, and Elo.</summary>
public sealed class RankingsCalls
{
    private readonly TennisClient _client;

    internal RankingsCalls(TennisClient client) => _client = client;

    /// <summary><c>GET /v1/rankings</c>: the singles rankings now, with each player's highest ranking and Elo. Free key.</summary>
    /// <param name="tour">Men or women.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CurrentAsync(string? tour = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/rankings", new Dictionary<string, object?> { ["tour"] = tour, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/rankings/{date}</c>: the list of the week of a date, men from 1973 and women from 2003. <c>list</c> is <c>singles</c> or, for women, <c>doubles</c>.</summary>
    /// <param name="date">A day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="tour">Men or women.</param>
    /// <param name="list">Singles or, for women, doubles.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> OnDateAsync(Day date, string? tour = null, string? list = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/rankings/{date}", new Dictionary<string, object?> { ["date"] = date, ["tour"] = tour, ["list"] = list, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/elo</c>: the players Elo rates highest, overall or on one surface. <c>surface</c> is <c>all</c>, <c>hard</c>, <c>clay</c> or <c>grass</c>. Free key.</summary>
    /// <param name="tour">Men or women.</param>
    /// <param name="surface">Hard, clay, grass or carpet.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> EloAsync(string? tour = null, string? surface = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/elo", new Dictionary<string, object?> { ["tour"] = tour, ["surface"] = surface, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);
}

/// <summary>Tournaments, their seasons, draws and champions, and the week's calendar.</summary>
public sealed class TournamentsCalls
{
    private readonly TennisClient _client;

    internal TournamentsCalls(TennisClient client) => _client = client;

    /// <summary><c>GET /v1/tournaments</c>: tournaments by name, tour or tier. Free key.</summary>
    /// <param name="search">Part of a name.</param>
    /// <param name="tour">Men or women.</param>
    /// <param name="tier">The level: slam, tour, challenger, itf, utr, team or other.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(string? search = null, string? tour = null, string? tier = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/tournaments", new Dictionary<string, object?> { ["search"] = search, ["tour"] = tour, ["tier"] = tier, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/tournaments/{id}</c>: a tournament and every season held. Free key.</summary>
    /// <param name="id">A tournament id, such as tn_1d50xrzv.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string id, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/tournaments/{id}", new Dictionary<string, object?> { ["id"] = id }, cancel);

    /// <summary><c>GET /v1/tournaments/{id}/champions</c>: the final of every season, and who has won it most. Free key.</summary>
    /// <param name="id">A tournament id, such as tn_1d50xrzv.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ChampionsAsync(string id, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/tournaments/{id}/champions", new Dictionary<string, object?> { ["id"] = id }, cancel);

    /// <summary><c>GET /v1/tournaments/{id}/{season}</c>: every match of one season.</summary>
    /// <param name="id">A tournament id, such as tn_1d50xrzv.</param>
    /// <param name="season">A year, such as 2026.</param>
    /// <param name="hasPoints">True for matches held point by point only.</param>
    /// <param name="hasStatistics">True for matches with statistics only.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SeasonAsync(string id, int season, bool? hasPoints = null, bool? hasStatistics = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/tournaments/{id}/{season}", new Dictionary<string, object?> { ["id"] = id, ["season"] = season, ["has_points"] = hasPoints, ["has_statistics"] = hasStatistics, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/tournaments/{id}/{season}/draw</c>: one season round by round, with seeds and entry.</summary>
    /// <param name="id">A tournament id, such as tn_1d50xrzv.</param>
    /// <param name="season">A year, such as 2026.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> DrawAsync(string id, int season, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/tournaments/{id}/{season}/draw", new Dictionary<string, object?> { ["id"] = id, ["season"] = season }, cancel);

    /// <summary><c>GET /v1/calendar</c>: the events played in the week of a date, this week when left out. <c>season</c>, or <c>from</c> and <c>to</c>, read further. Free key.</summary>
    /// <param name="date">A day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="tour">Men or women.</param>
    /// <param name="tier">The level: slam, tour, challenger, itf, utr, team or other.</param>
    /// <param name="season">A year, such as 2026.</param>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="surface">Hard, clay, grass or carpet.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CalendarAsync(Day? date = null, string? tour = null, string? tier = null, int? season = null, Day? from = null, Day? to = null, string? surface = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/calendar", new Dictionary<string, object?> { ["date"] = date, ["tour"] = tour, ["tier"] = tier, ["season"] = season, ["from"] = from, ["to"] = to, ["surface"] = surface, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);
}

/// <summary>Doubles matches and pairs.</summary>
public sealed class DoublesCalls
{
    private readonly TennisClient _client;

    internal DoublesCalls(TennisClient client) => _client = client;

    /// <summary><c>GET /v1/doubles</c>: every doubles match of a day, yesterday when left out, with both pairs and the score.</summary>
    /// <param name="date">A day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="tour">Men or women.</param>
    /// <param name="tier">The level: slam, tour, challenger, itf, utr, team or other.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> OnDayAsync(Day? date = null, string? tour = null, string? tier = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/doubles", new Dictionary<string, object?> { ["date"] = date, ["tour"] = tour, ["tier"] = tier, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/doubles/matches/{id}/statistics</c>: each pair's serve and return figures, where the match has them.</summary>
    /// <param name="id">A doubles match id, such as dm_e850tdkj.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatisticsAsync(string id, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/doubles/matches/{id}/statistics", new Dictionary<string, object?> { ["id"] = id }, cancel);

    /// <summary><c>GET /v1/doubles/matches/{id}/points</c>: every game and point, where the match has them.</summary>
    /// <param name="id">A doubles match id, such as dm_e850tdkj.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PointsAsync(string id, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/doubles/matches/{id}/points", new Dictionary<string, object?> { ["id"] = id }, cancel);

    /// <summary><c>GET /v1/doubles/pairs/{id}</c>: a pair's record together. <c>AllAsync()</c> goes through their matches, newest first.</summary>
    /// <param name="id">A pair id, such as dp_r4vnf0ew.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PairAsync(string id, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/doubles/pairs/{id}", new Dictionary<string, object?> { ["id"] = id, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);
}

/// <summary>What closing prices have said about results, counted over the whole archive.</summary>
public sealed class MarketsCalls
{
    private readonly TennisClient _client;

    internal MarketsCalls(TennisClient client) => _client = client;

    /// <summary><c>GET /v1/markets/accuracy</c>: how often the closing favourite won, by price, level, surface and season. Free key.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> AccuracyAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/markets/accuracy", null, cancel);

    /// <summary><c>GET /v1/markets/upsets</c>: the biggest upsets at Grand Slam and tour level, by closing price. Free key.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> UpsetsAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/markets/upsets", null, cancel);

    /// <summary><c>GET /v1/markets/margins</c>: each bookmaker's average margin since the start of last year.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> MarginsAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/markets/margins", null, cancel);
}

/// <summary>Who has won most.</summary>
public sealed class RecordsCalls
{
    private readonly TennisClient _client;

    internal RecordsCalls(TennisClient client) => _client = client;

    /// <summary><c>GET /v1/records</c>: the most matches won and the most titles, all time. Free key.</summary>
    /// <param name="tour">Men or women.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> AllTimeAsync(string? tour = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/records", new Dictionary<string, object?> { ["tour"] = tour }, cancel);

    /// <summary><c>GET /v1/records/{season}</c>: the most matches won and the most titles in one season. Free key.</summary>
    /// <param name="season">A year, such as 2026.</param>
    /// <param name="tour">Men or women.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SeasonAsync(int season, string? tour = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/records/{season}", new Dictionary<string, object?> { ["season"] = season, ["tour"] = tour }, cancel);
}

/// <summary>What is held, how current it is, and one search over it all.</summary>
public sealed class DatabaseCalls
{
    private readonly TennisClient _client;

    internal DatabaseCalls(TennisClient client) => _client = client;

    /// <summary><c>GET /v1/search</c>: players and tournaments together, by at least 2 letters of a name. Free key.</summary>
    /// <param name="q">At least 2 letters of a name.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(string q, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/search", new Dictionary<string, object?> { ["q"] = q }, cancel);

    /// <summary><c>GET /v1/meta/coverage</c>: what is held, season by season. Free key.</summary>
    /// <param name="season">A year, such as 2026.</param>
    /// <param name="tour">Men or women.</param>
    /// <param name="tier">The level: slam, tour, challenger, itf, utr, team or other.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CoverageAsync(int? season = null, string? tour = null, string? tier = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/meta/coverage", new Dictionary<string, object?> { ["season"] = season, ["tour"] = tour, ["tier"] = tier }, cancel);

    /// <summary><c>GET /v1/freshness</c>: the newest day held of each kind of data. Not counted as a call. Free key.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FreshnessAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/freshness", null, cancel);

    /// <summary><c>GET /v1/changes</c>: which matches were added, corrected or removed since a time in UTC, the last 24 hours when left out. <c>dataset</c> is <c>matches</c>, <c>points</c>, <c>statistics</c> or <c>odds</c>.</summary>
    /// <param name="since">A time: text in UTC, a DateTimeOffset, a DateTime or a DateOnly.</param>
    /// <param name="dataset">Matches, points, statistics or odds.</param>
    /// <param name="tour">Men or women.</param>
    /// <param name="perPage">Rows a page, up to 50.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ChangesAsync(Moment? since = null, string? dataset = null, string? tour = null, int? perPage = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/changes", new Dictionary<string, object?> { ["since"] = since, ["dataset"] = dataset, ["tour"] = tour, ["per_page"] = perPage, ["cursor"] = cursor }, cancel);
}

/// <summary>Your key.</summary>
public sealed class AccountCalls
{
    private readonly TennisClient _client;

    internal AccountCalls(TennisClient client) => _client = client;

    /// <summary><c>GET /v1/usage</c>: your plan, calls used, limits and the dates it reads. Not counted as a call. Free key.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> UsageAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/usage", null, cancel);
}
