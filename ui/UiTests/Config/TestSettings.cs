namespace UiTests.Config;

/// <summary>
/// Central test configuration. Every value can be overridden with an environment
/// variable so the same suite runs locally and in CI without code changes.
/// </summary>
public static class TestSettings
{
    public static string BaseUrl => Get("SAUCE_BASE_URL", "https://www.saucedemo.com");

    public static string StandardUser => Get("SAUCE_USERNAME", "standard_user");

    public static string Password => Get("SAUCE_PASSWORD", "secret_sauce");

    public static bool Headless => bool.TryParse(Get("HEADLESS", "true"), out var value) ? value : true;

    public static TimeSpan ExplicitWait =>
        TimeSpan.FromSeconds(int.TryParse(Get("EXPLICIT_WAIT_SECONDS", "10"), out var seconds) ? seconds : 10);

    private static string Get(string key, string fallback) =>
        Environment.GetEnvironmentVariable(key) is { Length: > 0 } value ? value : fallback;
}
