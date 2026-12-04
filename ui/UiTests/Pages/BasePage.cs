using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UiTests.Config;

namespace UiTests.Pages;

/// <summary>
/// Shared synchronization helpers. Every interaction waits explicitly for the
/// condition it needs; there are no fixed sleeps anywhere in the suite.
/// </summary>
public abstract class BasePage
{
    private static readonly By CartBadge = By.CssSelector(".shopping_cart_badge");
    private static readonly By CartLink = By.CssSelector(".shopping_cart_link");

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TestSettings.ExplicitWait);
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    protected IWebDriver Driver { get; }

    protected WebDriverWait Wait { get; }

    /// <summary>Number shown in the cart badge; the badge is absent when the cart is empty.</summary>
    public int CartCount
    {
        get
        {
            var badges = Driver.FindElements(CartBadge);
            return badges.Count == 0 ? 0 : int.Parse(badges[0].Text);
        }
    }

    public void WaitForCartCount(int expected)
    {
        try
        {
            Wait.Until(_ => CartCount == expected);
        }
        catch (WebDriverTimeoutException)
        {
            // Let the caller's assertion report the real value instead of a generic timeout.
        }
    }

    public CartPage OpenCart()
    {
        Click(CartLink);
        return new CartPage(Driver);
    }

    protected IWebElement WaitVisible(By locator) =>
        Wait.Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed ? element : null;
        })!;

    protected IReadOnlyList<IWebElement> WaitAllVisible(By locator) =>
        Wait.Until(d =>
        {
            var elements = d.FindElements(locator);
            return elements.Count > 0 && elements.All(e => e.Displayed) ? elements : null;
        })!;

    protected void Click(By locator) =>
        Wait.Until(d =>
        {
            var element = d.FindElement(locator);
            if (!element.Displayed || !element.Enabled)
            {
                return false;
            }

            element.Click();
            return true;
        });

    protected void Type(By locator, string text)
    {
        var element = WaitVisible(locator);
        element.Clear();
        element.SendKeys(text);
    }

    protected void WaitForUrl(string fragment) => Wait.Until(d => d.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase));
}
