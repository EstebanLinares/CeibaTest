using Allure.Net.Commons;
using Allure.NUnit;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using UiTests.Config;
using UiTests.Drivers;
using UiTests.Pages;

namespace UiTests.Tests;

/// <summary>
/// One fresh browser per test: no state (cookies, cart, session) leaks between tests,
/// so every test can run alone, in any order, or in parallel with other fixtures.
/// </summary>
[AllureNUnit]
public abstract class UiTestBase
{
    protected IWebDriver Driver { get; private set; } = null!;

    [SetUp]
    public void StartBrowser() => Driver = DriverFactory.CreateChrome();

    [TearDown]
    public void StopBrowser()
    {
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
            {
                AttachScreenshot();
            }
        }
        finally
        {
            Driver.Quit();
            Driver.Dispose();
        }
    }

    protected InventoryPage LoginAsStandardUser() =>
        new LoginPage(Driver).Open().LoginAs(TestSettings.StandardUser, TestSettings.Password);

    private void AttachScreenshot()
    {
        var screenshot = ((ITakesScreenshot)Driver).GetScreenshot();
        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots");
        Directory.CreateDirectory(directory);

        var safeName = string.Concat(TestContext.CurrentContext.Test.Name.Split(Path.GetInvalidFileNameChars()));
        var path = Path.Combine(directory, $"{safeName}.png");
        screenshot.SaveAsFile(path);

        TestContext.AddTestAttachment(path, "Screenshot at failure");
        AllureApi.AddAttachment("Screenshot at failure", "image/png", screenshot.AsByteArray, "png");
    }
}
