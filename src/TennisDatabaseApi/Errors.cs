using System.Globalization;
using System.Text.Json;

namespace TennisDatabaseApi;

/// <summary>Every exception of this package, so one <c>catch</c> covers them all.</summary>
public class TennisApiException : Exception
{
    internal TennisApiException(string message, Exception? inner = null) : base(message, inner) { }
}

/// <summary>No answer came back: a lost connection or the timeout. Tried again before it is thrown.</summary>
public sealed class NoAnswerException : TennisApiException
{
    internal NoAnswerException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>An error the API sent.</summary>
public class ApiException : TennisApiException
{
    internal ApiException(string message, int status, string code) : base(message) => (Status, Code) = (status, code);

    /// <summary>The HTTP status.</summary>
    public int Status { get; }

    /// <summary>The API's own word for it, which does not change.</summary>
    public string Code { get; }

    /// <summary>Quote it to support.</summary>
    public string? RequestId { get; private set; }

    /// <summary>The plan that opens the call, when the plan is what is missing.</summary>
    public string? PlanNeeded { get; private set; }

    /// <summary>How long the API asks to wait.</summary>
    public TimeSpan? RetryAfter { get; private set; }

    /// <summary>Everything the API said about it.</summary>
    public Row Details { get; private set; }

    internal static ApiException From(HttpResponseMessage got, JsonElement? body)
    {
        var said = body is { } b ? new Row(b).Part("error") : default;
        var status = (int)got.StatusCode;
        var code = said.Text("code") ?? $"http_{status}";
        var message = said.Text("message") ?? $"The API answered HTTP {status}.";
        ApiException e = status switch
        {
            401 => new AuthenticationException(message, status, code),
            403 => new UpgradeRequiredException(message, status, code),
            404 or 410 => new NotFoundException(message, status, code),
            400 or 422 => new InvalidRequestException(message, status, code),
            429 when code == "quota_exceeded" => new QuotaExceededException(message, status, code),
            429 => new RateLimitException(message, status, code),
            >= 500 => new ServerException(message, status, code),
            _ => new ApiException(message, status, code),
        };
        e.Details = said;
        e.RequestId = said.Text("request_id") ?? (got.Headers.TryGetValues("X-Request-Id", out var ids) ? ids.FirstOrDefault() : null);
        e.PlanNeeded = said.Value("plan_needed") switch
        {
            { ValueKind: JsonValueKind.Array } many => string.Join(", ", many.EnumerateArray().Select(x => x.ToString())),
            { } one => one.ToString(),
            _ => null,
        };
        if (got.Headers.TryGetValues("Retry-After", out var waits) && double.TryParse(waits.FirstOrDefault(), NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) && seconds is >= 0 and < 1e8)
        {
            e.RetryAfter = TimeSpan.FromSeconds(seconds);
        }
        return e;
    }
}

/// <summary>There is no key the API knows.</summary>
public sealed class AuthenticationException : ApiException
{
    internal AuthenticationException(string message, int status, string code) : base(message, status, code) { }
}

/// <summary>The call, or the date asked for, is on a bigger plan.</summary>
public sealed class UpgradeRequiredException : ApiException
{
    internal UpgradeRequiredException(string message, int status, string code) : base(message, status, code) { }
}

/// <summary>No such player, match, tournament or pair.</summary>
public sealed class NotFoundException : ApiException
{
    internal NotFoundException(string message, int status, string code) : base(message, status, code) { }
}

/// <summary>A parameter is missing, malformed or unknown. The message names it.</summary>
public sealed class InvalidRequestException : ApiException
{
    internal InvalidRequestException(string message, int status, string code) : base(message, status, code) { }
}

/// <summary>Too many calls this minute, and the retries ran out.</summary>
public class RateLimitException : ApiException
{
    internal RateLimitException(string message, int status, string code) : base(message, status, code) { }
}

/// <summary>The day's calls of a free key, or the month's of a plan, are spent. Never tried again.</summary>
public sealed class QuotaExceededException : RateLimitException
{
    internal QuotaExceededException(string message, int status, string code) : base(message, status, code) { }
}

/// <summary>Something went wrong on the API's side. Tried again before it is thrown.</summary>
public sealed class ServerException : ApiException
{
    internal ServerException(string message, int status, string code) : base(message, status, code) { }
}
