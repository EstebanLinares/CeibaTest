using OpenQA.Selenium;
using UiTests.Config;

namespace UiTests.Pages;

public sealed class LoginPage : BasePage
{
    private static readonly By Username = By.Id("user-name");
    private static readonly By Password = By.Id("password");
    private static readonly By LoginButton = By.Id("login-button");
    private static readonly By Error = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver) : base(driver)
    {
    }

    public LoginPage Open()
    {
        Driver.Navigate().GoToUrl(TestSettings.BaseUrl);
        WaitVisible(LoginButton);
        return this;
    }

    public InventoryPage LoginAs(string username, string password)
    {
        Submit(username, password);
        return new InventoryPage(Driver).WaitUntilLoaded();
    }

    public void Submit(string username, string password)
    {
        Type(Username, username);
        Type(Password, password);
        Click(LoginButton);
    }

    public string ErrorMessage => WaitVisible(Error).Text;
}
