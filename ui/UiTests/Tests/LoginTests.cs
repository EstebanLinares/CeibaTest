using Allure.Net.Commons;
using Allure.NUnit.Attributes;
using UiTests.Config;
using UiTests.Pages;

namespace UiTests.Tests;

[TestFixture]
[Category("UI")]
[AllureFeature("Authentication")]
public class LoginTests : UiTestBase
{
    [Test]
    [AllureSeverity(SeverityLevel.blocker)]
    [Description("TC-UI-08: valid credentials open the inventory.")]
    public void Login_WithValidCredentials_OpensInventory()
    {
        var inventory = LoginAsStandardUser();

        Assert.That(inventory.GetProducts(), Is.Not.Empty);
    }

    [TestCase("locked_out_user", "secret_sauce", "Epic sadface: Sorry, this user has been locked out.",
        TestName = "TC-UI-09 Login with locked out user")]
    [TestCase("standard_user", "wrong_password", "Epic sadface: Username and password do not match any user in this service",
        TestName = "TC-UI-10 Login with wrong password")]
    [TestCase("", "secret_sauce", "Epic sadface: Username is required",
        TestName = "TC-UI-11 Login without username")]
    [AllureSeverity(SeverityLevel.normal)]
    public void Login_WithInvalidCredentials_ShowsError(string username, string password, string expectedError)
    {
        var login = new LoginPage(Driver).Open();

        login.Submit(username, password);

        Assert.Multiple(() =>
        {
            Assert.That(login.ErrorMessage, Is.EqualTo(expectedError));
            Assert.That(Driver.Url, Does.Not.Contain("inventory.html"));
        });
    }
}
