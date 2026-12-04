namespace ApiTests.Config;

/// <summary>API configuration; every value can be overridden through environment variables.</summary>
public static class ApiSettings
{
    public static string BaseUrl => Get("BOOKER_BASE_URL", "https://restful-booker.herokuapp.com");

    public static string Username => Get("BOOKER_USERNAME", "admin");

    public static string Password => Get("BOOKER_PASSWORD", "password123");

    /// <summary>
    /// Response time budget per request. The service runs on a shared Heroku dyno, so the
    /// budget is generous; the load test (k6) is where latency is analysed in depth.
    /// </summary>
    public static TimeSpan MaxResponseTime =>
        TimeSpan.FromMilliseconds(int.TryParse(Get("MAX_RESPONSE_TIME_MS", "3000"), out var ms) ? ms : 3000);

    private static string Get(string key, string fallback) =>
        Environment.GetEnvironmentVariable(key) is { Length: > 0 } value ? value : fallback;
}
