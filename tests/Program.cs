// The tests of the client. They need no packages, no network and no key: dotnet run --project tests
using System.Net;
using System.Text;
using System.Text.Json;
using TennisDatabaseApi;

var failed = 0;
void Check(string what, bool ok, object? got = null)
{
    failed += ok ? 0 : 1;
    Console.WriteLine($"{(ok ? "ok  " : "BAD ")} {what}{(ok || got is null ? "" : $": {(got is IEnumerable<string> l ? string.Join(" | ", l) : got)}")}");
}

async Task<Exception?> Thrown(Func<Task> what)
{
    try
    {
        await what();
        return null;
    }
    catch (Exception e)
    {
        return e;
    }
}

static Reply Ok(string data, string meta = "{}", params string[] headers) => new(200, $"{{\"data\":{data},\"meta\":{meta}}}", headers);
static Reply No(int status, string code, params string[] headers) => new(status, $"{{\"error\":{{\"code\":\"{code}\",\"message\":\"Said {code}.\",\"plan_needed\":[\"pro\",\"elite\"]}}}}", headers);

// Answers come from a list, the last one again and again, and waits are noted and not waited.
(TennisClient, Stub, List<double>) Make(params Reply[] replies)
{
    var stub = new Stub(replies);
    var waits = new List<double>();
    var client = new TennisClient("key_test_only", new TennisClientOptions { Handler = stub, BaseUrl = "https://x.test/" }) { Sleep = (t, _) => { waits.Add(t.TotalSeconds); return Task.CompletedTask; } };
    return (client, stub, waits);
}

{
    var (c, stub, _) = Make(Ok("{\"name\":\"A\",\"in\":{\"side\":3.7,\"text\":\"12\",\"yes\":true,\"no\":null}}", "{\"note\":\"b\"}", "x-quota-remaining: 49"));
    var a = await c.Matches.LiveMatchAsync("id/1 x");
    Check("reads the answer", a.Row.Text("name") == "A" && a.Meta.Text("note") == "b" && a.Rows.Count == 0 && !a.HasMore);
    Check("the address and the key", stub.Asked[0] == "https://x.test/v1/live/id%2F1%20x" && stub.Last!.Headers.Authorization!.ToString() == "Bearer key_test_only", stub.Asked);
    Check("names itself", stub.Last!.Headers.UserAgent.ToString().StartsWith("tennisdatabaseapi-csharp/1.0.0 dotnet/"));
    Check("the limits", c.Limits.QuotaRemaining == 49 && c.Limits.PerMinute is null && c.Limits.ToString().Contains("49"), c.Limits);
    Check("fields inside", a.Row.Number("in.side") == 3.7 && a.Row.Int("in.side") == 3 && a.Row.Int("in.text") == 12 && a.Row.Text("in.side") == "3.7" && a.Row.Bool("in.yes") == true && a.Row.Text("in.yes") == "true" && a.Row.Part("in").Bool("yes") == true);
    Check("a missing field is null", a.Row.Text("in.no") is null && !a.Row.Has("in.no") && a.Row.Int("no.such.field") is null && a.Row.Part("none").Text("x") is null && a.Row.Rows("none").Count == 0 && a.Row.Part("none").ToString() == "" && !a.Row.Part("none").Names.Any());
    Check("a type of your own", a.As<Own>()!.Name == "A" && a.As<Own>()!.In!.Side == 3.7);
}
{
    Check("the key is never shown", !Make().Item1.ToString().Contains("key_test"));
    var before = Environment.GetEnvironmentVariable("TENNIS_API_KEY");
    Environment.SetEnvironmentVariable("TENNIS_API_KEY", null);
    Check("a key is needed", await Thrown(() => Task.FromResult(new TennisClient())) is TennisApiException && await Thrown(() => Task.FromResult(new TennisClient("  "))) is TennisApiException);
    Environment.SetEnvironmentVariable("TENNIS_API_KEY", "k");
    using (new TennisClient())
    {
        Check("and is taken from the environment", true);
    }
    Environment.SetEnvironmentVariable("TENNIS_API_KEY", before);
}
{
    var (c, _, _) = Make();
    var url = c.Address("/v1/x/{id}/y", new Dictionary<string, object?> { ["id"] = "a/b c", ["on"] = new DateOnly(2026, 1, 2), ["at"] = new DateTime(2026, 1, 2, 23, 4, 5), ["day"] = (Day)"2026-01-03", ["women"] = false, ["limit"] = 0, ["line"] = 6.5, ["many"] = new[] { "a", "b" }, ["none"] = null });
    Check("values become what the API reads", url == "https://x.test/v1/x/a%2Fb%20c/y?on=2026-01-02&at=2026-01-02&day=2026-01-03&women=false&limit=0&line=6.5&many=a%2Cb", url);
    Check("a missing part of the path is said", await Thrown(() => c.GetAsync("/v1/x/{id}")) is ArgumentException { Message: var m } && m.StartsWith("id is required"));
    // A comma as the decimal point must not reach the API.
    System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("") { NumberFormat = { NumberDecimalSeparator = "," } };
    Check("whatever the computer's language", c.Address("/x", new Dictionary<string, object?> { ["line"] = 6.5 }).EndsWith("line=6.5"));
    System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
}
{
    var (c, stub, _) = Make(Ok("[{\"n\":1},{\"n\":2}]", "{\"next_cursor\":\"b\"}"), Ok("[{\"n\":3}]", "{\"next_cursor\":\"c\"}"), Ok("[{\"n\":4}]", "{\"next_cursor\":null}"));
    var first = await c.Matches.OnDayAsync(from: "2026-01-01", limit: 2);
    var all = new List<int?>();
    await foreach (var row in first.AllAsync())
    {
        all.Add(row.Int("n"));
    }
    Check("walks every page", all.SequenceEqual(new int?[] { 1, 2, 3, 4 }) && stub.Asked.Count == 3 && stub.Asked[1] == "https://x.test/v1/matches?from=2026-01-01&limit=2&cursor=b", stub.Asked);
}
{
    var (c, stub, _) = Make(Ok("[{\"n\":1},{\"n\":2}]", "{\"next_cursor\":\"b\"}"));
    var some = await (await c.Matches.OnDayAsync()).TakeAsync(2);
    var none = await (await c.Matches.OnDayAsync()).TakeAsync(0);
    Check("stops at the number asked for", some.Count == 2 && none.Count == 0 && stub.Asked.Count == 2, stub.Asked);
}
{
    var (c, stub, _) = Make(Ok("[{\"n\":1}]", "{\"next_cursor\":\"y\"}"), Ok("[]", "{\"next_cursor\":\"y\"}"));
    Check("a cursor that never moves on does not loop", (await (await c.Matches.OnDayAsync()).TakeAsync(9)).Count == 1 && stub.Asked.Count == 2);
}
{
    var (c, _, _) = Make(Ok("{\"total\":2,\"weeks\":[{\"n\":1}]}", "{\"next_cursor\":\"b\"}"), Ok("{\"total\":2,\"weeks\":[{\"n\":2}]}"));
    Check("rows beside other details are walked too", (await (await c.Matches.OnDayAsync()).TakeAsync(9)).Count == 2);
}
foreach (var (status, code, kind) in new (int, string, Type)[] { (401, "unauthorized", typeof(AuthenticationException)), (403, "upgrade_required", typeof(UpgradeRequiredException)), (404, "not_found", typeof(NotFoundException)), (400, "bad", typeof(InvalidRequestException)),
    (422, "bad", typeof(InvalidRequestException)), (429, "quota_exceeded", typeof(QuotaExceededException)), (418, "teapot", typeof(ApiException)) })
{
    var (c, stub, _) = Make(No(status, code, "Retry-After: 1", "X-Request-Id: req_1"));
    var e = await Thrown(() => c.Markets.AccuracyAsync()) as ApiException;
    Check($"{status} {code} is {kind.Name} at once", e?.GetType() == kind && e.Status == status && e.Code == code && e.Message == $"Said {code}." && e.RequestId == "req_1" && e.PlanNeeded == "pro, elite" && stub.Asked.Count == 1, e);
}
{
    var (c, _, waits) = Make(No(429, "rate_limited", "Retry-After: 7"), Ok("[]"));
    await c.Markets.AccuracyAsync();
    Check("waits as long as the API asks", waits.SequenceEqual([7.0]));
    (c, _, waits) = Make(No(429, "rate_limited", "Retry-After: 120"));
    Check("but not too long", await Thrown(() => c.Markets.AccuracyAsync()) is RateLimitException { RetryAfter.TotalSeconds: 120 } && waits.Count == 0);
}
{
    var (c, stub, waits) = Make(new Reply(500, "oops"), new Reply(0, ""), Ok("[]"));
    await c.Markets.AccuracyAsync();
    Check("server errors and lost connections are tried twice more", stub.Asked.Count == 3 && waits[0] >= 0.5 && waits[1] >= 1);
    (c, stub, _) = Make(new Reply(502, "<html>"));
    Check("and then thrown", await Thrown(() => c.Markets.AccuracyAsync()) is ServerException { Code: "http_502" } && stub.Asked.Count == 3);
    (c, stub, _) = Make(new Reply(0, ""));
    Check("so is no answer", await Thrown(() => c.Markets.AccuracyAsync()) is NoAnswerException && stub.Asked.Count == 3);
}
{
    var slow = new TennisClient("k", new TennisClientOptions { Handler = new Stub([new Reply(-1, "")]), Timeout = TimeSpan.FromMilliseconds(20), MaxRetries = 0 });
    Check("no answer in time", await Thrown(() => slow.Markets.AccuracyAsync()) is NoAnswerException { Message: var said } && said.Contains("0.02 seconds"));
    using var stop = new CancellationTokenSource(20);
    var held = new TennisClient("k", new TennisClientOptions { Handler = new Stub([new Reply(-1, "")]) });
    Check("a call can be stopped", await Thrown(() => held.Markets.AccuracyAsync(stop.Token)) is OperationCanceledException);
}
foreach (var body in new[] { "<html>", "null", "[]", "{}", "3" })
{
    Check($"{body} is not an answer", await Thrown(() => Make(new Reply(200, body)).Item1.Markets.AccuracyAsync()) is ApiException { Code: "bad_answer" });
}
{
    var (c, stub, _) = Make(new Reply(302, "", "Location: https://elsewhere.test/"));
    Check("a redirect is not followed", await Thrown(() => c.Markets.AccuracyAsync()) is ApiException { Status: 302 } && stub.Asked.Count == 1);
}
{
    var (c, stub, _) = Make(Ok("[]"));
    await c.Database.ChangesAsync(since: new DateTimeOffset(2026, 1, 2, 6, 30, 0, TimeSpan.FromHours(7)));
    await c.Database.ChangesAsync(since: "2026-01-01T23:30:00Z");
    Check("a moment is sent in UTC, with its time", stub.Asked.All(a => a == "https://x.test/v1/changes?since=2026-01-01T23%3A30%3A00Z"), stub.Asked);
}
{
    // Every call by its own path, with every parameter it takes, and none missing from the README.
    var text = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "endpoints.json"));
    var readme = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "README.md"));
    var listed = JsonDocument.Parse(text).RootElement.EnumerateArray().ToDictionary(x => x.GetProperty("call").GetString()!, x => x);
    var (c, stub, _) = Make(Ok("[]"));
    var wrong = new List<string>();
    var seen = new HashSet<string>();
    foreach (var group in typeof(TennisClient).GetProperties().Where(p => p.PropertyType.Name.EndsWith("Calls")))
    {
        foreach (var method in group.PropertyType.GetMethods().Where(m => m.Name.EndsWith("Async")))
        {
            var call = $"{group.Name}.{method.Name}";
            seen.Add(call);
            if (!listed.TryGetValue(call, out var spec))
            {
                wrong.Add($"{call} is not listed");
                continue;
            }
            var n = 0;
            var names = spec.GetProperty("params").EnumerateArray().Select(x => x.GetString()!).ToList();
            var given = method.GetParameters().Select(p => (Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType) switch
            {
                var t when t == typeof(string) => $"v{++n}",
                var t when t == typeof(int) => ++n,
                var t when t == typeof(double) => ++n + 0.5,
                var t when t == typeof(Day) => new Day($"v{++n}"),
                var t when t == typeof(bool) => ++n > 0,
                var t when t == typeof(Moment) => new Moment($"v{++n}"),
                _ => (object)CancellationToken.None,
            }).ToArray();
            await (Task<Answer>)method.Invoke(group.GetValue(c), given)!;
            var values = given.SkipLast(1).Select(v => v is bool ? "true" : FormattableString.Invariant($"{v}")).ToList();
            var path = spec.GetProperty("path").GetString()!;
            var query = new List<string>();
            foreach (var (name, value) in names.Zip(values))
            {
                if (path.Contains($"{{{name}}}"))
                {
                    path = path.Replace($"{{{name}}}", value);
                }
                else
                {
                    query.Add($"{name}={value}");
                }
            }
            var want = "https://x.test" + path + (query.Count > 0 ? "?" + string.Join('&', query) : "");
            if (names.Count != values.Count || stub.Asked[^1] != want)
            {
                wrong.Add($"{call}: {stub.Asked[^1]} and not {want}");
            }
            if (!readme.Contains($"| `{call}` | [`GET {spec.GetProperty("path").GetString()}`]"))
            {
                wrong.Add($"{call} is not in the README");
            }
        }
    }
    Check($"all {listed.Count} calls", wrong.Count == 0 && seen.SetEquals(listed.Keys), wrong);
}
Console.WriteLine(failed == 0 ? "all passed" : $"{failed} not right");
return failed == 0 ? 0 : 1;

internal sealed record Reply(int Status, string Body, params string[] Headers);

internal sealed record Inside(double Side);

internal sealed record Own(string Name, Inside? In);

/// <summary>Stands in for the network. Status 0 is a lost connection, and -1 never answers.</summary>
internal sealed class Stub(Reply[] replies) : HttpMessageHandler
{
    public List<string> Asked { get; } = [];

    public HttpRequestMessage? Last { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancel)
    {
        Asked.Add(request.RequestUri!.AbsoluteUri);
        Last = request;
        var reply = replies[Math.Min(Asked.Count, replies.Length) - 1];
        if (reply.Status == -1)
        {
            await Task.Delay(-1, cancel);
        }
        if (reply.Status == 0)
        {
            throw new HttpRequestException("The connection was lost.");
        }
        var answer = new HttpResponseMessage((HttpStatusCode)reply.Status) { Content = new StringContent(reply.Body, Encoding.UTF8, "application/json") };
        foreach (var h in reply.Headers)
        {
            var at = h.IndexOf(": ", StringComparison.Ordinal);
            answer.Headers.TryAddWithoutValidation(h[..at], h[(at + 2)..]);
        }
        return answer;
    }
}
