using OpenQA.Selenium;
using Reqnroll;
using UiTests.Pages;
using UiTests.Support;

namespace UiTests.StepDefinitions;

[Binding]
public sealed class LoginSteps(IWebDriver driver, ShoppingState state)
{
    private LoginPage? _loginPage;

    [Given("I am logged in as the standard user")]
    public void GivenIAmLoggedInAsTheStandardUser()
    {
        var user = TestUsers.Get("standard user");
        state.Inventory = new LoginPage(driver).Open().LoginAs(user.Username, user.Password);
    }

    [Given("I am on the login page")]
    public void GivenIAmOnTheLoginPage() => _loginPage = new LoginPage(driver).Open();

    [When("I log in as the {string}")]
    public void WhenILogInAs(string userAlias)
    {
        var user = TestUsers.Get(userAlias);
        LoginPage.Submit(user.Username, user.Password);
    }

    [Then("I see the login error {string}")]
    public void ThenISeeTheLoginError(string expected) => Assert.That(LoginPage.ErrorMessage, Is.EqualTo(expected));

    [Then("I stay on the login page")]
    public void ThenIStayOnTheLoginPage() => Assert.That(driver.Url, Does.Not.Contain("inventory.html"));

    [Then("I see the product catalog")]
    public void ThenISeeTheProductCatalog() => Assert.That(state.RequireInventory().GetProducts(), Is.Not.Empty);

    private LoginPage LoginPage => _loginPage ?? throw new InvalidOperationException("Open the login page first.");
}
