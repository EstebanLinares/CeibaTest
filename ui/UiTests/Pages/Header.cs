using OpenQA.Selenium;

namespace UiTests.Pages;

/// <summary>The header shown on every page after login (cart badge and cart link).</summary>
public sealed class Header(IWebDriver driver) : BasePage(driver);
