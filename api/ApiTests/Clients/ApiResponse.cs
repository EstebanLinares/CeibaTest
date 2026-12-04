using System.Net;
using System.Text.Json;

namespace ApiTests.Clients;

/// <summary>Raw HTTP result plus the measured round-trip time, so tests can assert on all of them.</summary>
public sealed record ApiResponse(HttpStatusCode StatusCode, string Body, string? ContentType, TimeSpan Elapsed)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = false };

    public int Status => (int)StatusCode;

    public T As<T>() =>
        JsonSerializer.Deserialize<T>(Body, JsonOptions)
        ?? throw new InvalidOperationException($"Response body could not be read as {typeof(T).Name}: {Body}");

    public override string ToString() => $"{Status} in {Elapsed.TotalMilliseconds:F0} ms: {Body}";
}
