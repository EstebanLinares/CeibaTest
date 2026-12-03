using Allure.Net.Commons;
using OpenQA.Selenium;
using Reqnroll;
using Reqnroll.BoDi;
using UiTests.Drivers;

namespace UiTests.Hooks;

/// <summary>
/// One fresh browser per scenario, shared with every step class through context injection.
/// No state (cookies, cart, session) leaks between scenarios.
/// </summary>
[Binding]
public sealed class BrowserHooks(IObjectContainer container, ScenarioContext scenario)
{
    private IWebDriver? _driver;

    [BeforeScenario]
    public void StartBrowser()
    {
        _driver = DriverFactory.CreateChrome();
        container.RegisterInstanceAs(_driver);
    }

    [AfterScenario]
    public void StopBrowser()
    {
        if (_driver is null)
        {
            return;
        }

        try
        {
            if (scenario.TestError is not null)
            {
                AttachScreenshot(_driver);
            }
        }
        finally
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }

    private void AttachScreenshot(IWebDriver driver)
    {
        var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots");
        Directory.CreateDirectory(directory);

        var safeName = string.Concat(scenario.ScenarioInfo.Title.Split(Path.GetInvalidFileNameChars()));
        var path = Path.Combine(directory, $"{safeName}.png");
        screenshot.SaveAsFile(path);

        TestContext.AddTestAttachment(path, "Screenshot at failure");
        AllureApi.AddAttachment("Screenshot at failure", "image/png", screenshot.AsByteArray, "png");
    }
}
