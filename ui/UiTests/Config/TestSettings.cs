namespace UiTests.Config;

/// <summary>
/// Central test configuration. Every value can be overridden with an environment
/// variable so the same suite runs locally and in CI without code changes.
/// </summary>
public static class TestSettings
{
    public static string BaseUrl => Get("SAUCE_BASE_URL", "https://www.saucedemo.com");

    public static string StandardUser => Get("SAUCE_USERNAME", "standard_user");

    public static string LockedOutUser => Get("SAUCE_LOCKED_USERNAME", "locked_out_user");

    public static string Password => Get("SAUCE_PASSWORD", "secret_sauce");

    public static bool Headless => bool.TryParse(Get("HEADLESS", "false"), out var value) ? value : false;

    public static TimeSpan ExplicitWait =>
        TimeSpan.FromSeconds(int.TryParse(Get("EXPLICIT_WAIT_SECONDS", "10"), out var seconds) ? seconds : 10);

    /// <summary>
    /// Demo mode only: pause after each Gherkin step so a person can follow the browser.
    /// It is not a synchronization mechanism (explicit waits do that). Defaults to 500 ms for
    /// local runs; set STEP_DELAY_MS=0 to disable it (the pipeline does).
    /// </summary>
    public static TimeSpan StepDelay =>
        TimeSpan.FromMilliseconds(int.TryParse(Get("STEP_DELAY_MS", "500"), out var ms) && ms >= 0 ? ms : 500);

    private static string Get(string key, string fallback) =>
        Environment.GetEnvironmentVariable(key) is { Length: > 0 } value ? value : fallback;
}
