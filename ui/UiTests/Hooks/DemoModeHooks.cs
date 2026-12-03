using Reqnroll;
using UiTests.Config;

namespace UiTests.Hooks;

/// <summary>
/// Optional "slow motion" for live demos: when STEP_DELAY_MS is set, waits after every
/// Gherkin step so the browser actions can be followed by eye.
/// This is NOT synchronization: every interaction already uses explicit waits, and the
/// suite passes identically with the delay at 0 (the default, and always in CI).
/// </summary>
[Binding]
public sealed class DemoModeHooks
{
    [AfterStep]
    public static async Task PauseForDemo()
    {
        if (TestSettings.StepDelay > TimeSpan.Zero)
        {
            await Task.Delay(TestSettings.StepDelay);
        }
    }
}
