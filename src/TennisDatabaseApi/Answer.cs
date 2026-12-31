using System.Globalization;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace TennisDatabaseApi;

/// <summary>One answer: the data, what the API said about it, and for lists every page after it.</summary>
public sealed class Answer
{
    private readonly TennisClient _client;
    private readonly string _path;
    private readonly IReadOnlyDictionary<string, object?> _parameters;

    internal Answer(TennisClient client, string path, IReadOnlyDictionary<string, object?> parameters, JsonElement data, Row meta, HttpResponseHeaders headers)
    {
        (_client, _path, _parameters, Data, Meta, Headers) = (client, path, parameters, data, meta, headers);
    }

    /// <summary>What was asked for, as the API sent it.</summary>
    public JsonElement Data { get; }

    /// <summary>What the API said about it: counts, paging and notes.</summary>
    public Row Meta { get; }

    /// <summary>The headers of the answer.</summary>
    public HttpResponseHeaders Headers { get; }

    /// <summary>An answer that is a single record. Every field of it is null when the answer is a list.</summary>
    public Row Row => new(Data);

    /// <summary>The rows of this page, wherever the answer keeps them.</summary>
    public IReadOnlyList<Row> Rows
    {
        get
        {
            if (Data.ValueKind == JsonValueKind.Array)
            {
                return Row.List(Data);
            }
            foreach (var name in Lists)
            {
                if (Row.Value(name) is { ValueKind: JsonValueKind.Array } rows)
                {
                    return Row.List(rows);
                }
            }
            return [];
        }
    }

    // Where some answers keep their rows, beside other details.
    private static readonly string[] Lists = ["weeks", "before_each_match", "matches"];

    /// <summary>Whether there is a page after this one.</summary>
    public bool HasMore => Cursor is not null;

    private string? Cursor => Meta.Text("next_cursor") is { Length: > 0 } cursor ? cursor : null;

    /// <summary>Reads the answer into a type of your own. Names such as <c>full_name</c> fit <c>FullName</c>.</summary>
    public T? As<T>(JsonSerializerOptions? options = null) => Data.Deserialize<T>(options ?? Own);

    private static readonly JsonSerializerOptions Own = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower, PropertyNameCaseInsensitive = true };

    /// <summary>Asks for the page after this one, and gives null after the last.</summary>
    public async Task<Answer?> NextAsync(CancellationToken cancel = default)
    {
        if (Cursor is not { } cursor)
        {
            return null;
        }
        var parameters = new Dictionary<string, object?>(_parameters);
        parameters.Remove("page");
        parameters["cursor"] = cursor;
        var page = await _client.GetAsync(_path, parameters, cancel).ConfigureAwait(false);
        // A cursor that never moves on must not loop for ever.
        return page.Rows.Count == 0 && page.Cursor == cursor ? null : page;
    }

    /// <summary>This page and every one after it, each asked for as it is reached.</summary>
    public async IAsyncEnumerable<Answer> PagesAsync([EnumeratorCancellation] CancellationToken cancel = default)
    {
        for (var page = this; page is not null; page = await page.NextAsync(cancel).ConfigureAwait(false))
        {
            yield return page;
        }
    }

    /// <summary>The rows of every page, each page asked for as it is reached.</summary>
    /// <param name="max">Stop after this many. Every row when left out.</param>
    /// <param name="cancel">Stops the walk.</param>
    public async IAsyncEnumerable<Row> AllAsync(int max = int.MaxValue, [EnumeratorCancellation] CancellationToken cancel = default)
    {
        if (max <= 0)
        {
            yield break;
        }
        await foreach (var page in PagesAsync(cancel).ConfigureAwait(false))
        {
            foreach (var row in page.Rows)
            {
                yield return row;
                if (--max == 0)
                {
                    yield break;
                }
            }
        }
    }

    /// <summary>The first so many rows in a list, asking for further pages as needed.</summary>
    public async Task<IReadOnlyList<Row>> TakeAsync(int max, CancellationToken cancel = default)
    {
        var rows = new List<Row>();
        await foreach (var row in AllAsync(max, cancel).ConfigureAwait(false))
        {
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>The data as JSON.</summary>
    public override string ToString() => Data.GetRawText();
}

/// <summary>One record. A dot in a name goes inside: <c>Text("winner.name")</c>. A field that is missing or null gives null, and never an exception.</summary>
public readonly struct Row
{
    private readonly JsonElement _json;

    internal Row(JsonElement json) => _json = json;

    internal static IReadOnlyList<Row> List(JsonElement list) => [.. list.EnumerateArray().Select(x => new Row(x))];

    /// <summary>A field as JSON, or null when it is missing or null.</summary>
    public JsonElement? Value(string name)
    {
        var at = _json;
        foreach (var part in name.Split('.'))
        {
            if (at.ValueKind != JsonValueKind.Object || !at.TryGetProperty(part, out at))
            {
                return null;
            }
        }
        return at.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined ? null : at;
    }

    /// <summary>Whether a field is there and is not null.</summary>
    public bool Has(string name) => Value(name) is not null;

    /// <summary>A field as text. A number or a yes or no is written out.</summary>
    public string? Text(string name) => Value(name) switch
    {
        { ValueKind: JsonValueKind.String } v => v.GetString(),
        { ValueKind: JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False } v => v.GetRawText(),
        _ => null,
    };

    /// <summary>A field as a number.</summary>
    public double? Number(string name) => double.TryParse(Text(name), NumberStyles.Float, CultureInfo.InvariantCulture, out var n) ? n : null;

    /// <summary>A field as a whole number. A fraction is cut off.</summary>
    public int? Int(string name) => Number(name) is { } n and >= int.MinValue and <= int.MaxValue ? (int)n : null;

    /// <summary>A field that is yes or no.</summary>
    public bool? Bool(string name) => Value(name) switch
    {
        { ValueKind: JsonValueKind.True } => true,
        { ValueKind: JsonValueKind.False } => false,
        _ => null,
    };

    /// <summary>A record inside this one.</summary>
    public Row Part(string name) => new(Value(name) ?? default);

    /// <summary>A list of records inside this one. It is empty when there is none.</summary>
    public IReadOnlyList<Row> Rows(string name) => Value(name) is { ValueKind: JsonValueKind.Array } list ? List(list) : [];

    /// <summary>The names of the fields.</summary>
    public IEnumerable<string> Names => _json.ValueKind == JsonValueKind.Object ? _json.EnumerateObject().Select(p => p.Name) : [];

    /// <summary>The record as JSON.</summary>
    public override string ToString() => _json.ValueKind == JsonValueKind.Undefined ? "" : _json.GetRawText();
}
