using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using UiTests.Config;

namespace UiTests.Drivers;

/// <summary>
/// Creates an isolated Chrome session per test. Selenium Manager resolves the
/// matching chromedriver automatically, so no driver binary is committed.
/// </summary>
public static class DriverFactory
{
    public static IWebDriver CreateChrome()
    {
        var options = new ChromeOptions();

        if (TestSettings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArguments(
            "--window-size=1920,1080",
            "--incognito",
            "--no-sandbox",
            "--disable-dev-shm-usage",
            "--disable-search-engine-choice-screen");

        // Chrome's password manager shows a "password found in a data breach" dialog
        // for the public demo credentials, which blocks clicks on the page.
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        var driver = new ChromeDriver(options);

        // Implicit waits stay at zero: mixing them with explicit waits produces
        // unpredictable timeouts. Synchronization is done only with WebDriverWait.
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);

        return driver;
    }
}
