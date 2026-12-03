using Allure.Net.Commons;
using Allure.NUnit.Attributes;
using UiTests.Models;
using UiTests.Support;

namespace UiTests.Tests;

[TestFixture]
[Category("UI")]
[AllureFeature("Flow 2 - Cart and validations")]
public class CartFlowTests : UiTestBase
{
    [Test]
    [Category("Smoke")]
    [AllureSeverity(SeverityLevel.critical)]
    [Description("TC-UI-02: add three products, remove the most expensive one and try to check out without customer data.")]
    public void Cart_RemoveMostExpensiveProduct_AndCheckoutWithoutData_ShowsError()
    {
        var inventory = LoginAsStandardUser();

        // Random but reproducible: the seed is logged, re-run with it to get the same products.
        var seed = Environment.TickCount;
        var selected = TestDataFactory.PickDistinct(inventory.GetProducts(), 3, seed);
        TestContext.WriteLine($"Seed {seed}. Selected: {string.Join(", ", selected)}");

        AllureApi.Step("Add three different products", () =>
        {
            foreach (var product in selected)
            {
                inventory.AddToCart(product);
            }
        });
        Assert.That(inventory.CartCount, Is.EqualTo(3), "Cart badge after adding three products.");

        var cart = inventory.OpenCart();
        var itemsInCart = cart.GetItems();
        Assert.That(itemsInCart, Is.EquivalentTo(selected), "Cart must contain exactly the selected products.");

        // The product to remove is decided by price, read from the cart itself.
        var mostExpensive = itemsInCart.MaxBy(p => p.Price)!;
        TestContext.WriteLine($"Removing most expensive: {mostExpensive}");

        AllureApi.Step("Remove the most expensive product", () => { cart.Remove(mostExpensive); });

        Assert.Multiple(() =>
        {
            Assert.That(cart.CartCount, Is.EqualTo(2), "Cart badge after removing one product.");
            Assert.That(cart.GetItems(), Is.EquivalentTo(selected.Where(p => p != mostExpensive)),
                "Only the most expensive product must be removed.");
        });

        var information = cart.Checkout().ContinueExpectingError();

        Assert.Multiple(() =>
        {
            Assert.That(information.ErrorMessage, Is.EqualTo("Error: First Name is required"));
            Assert.That(information.IsStillOnInformationStep, Is.True, "Checkout must not advance without data.");
            Assert.That(information.CartCount, Is.EqualTo(2), "Cart must keep its items after a rejected checkout.");
        });
    }

    [TestCase("", "Buyer", "050001", "Error: First Name is required", TestName = "TC-UI-03 Checkout without first name")]
    [TestCase("Test", "", "050001", "Error: Last Name is required", TestName = "TC-UI-04 Checkout without last name")]
    [TestCase("Test", "Buyer", "", "Error: Postal Code is required", TestName = "TC-UI-05 Checkout without postal code")]
    [AllureSeverity(SeverityLevel.normal)]
    public void Checkout_MissingRequiredField_ShowsSpecificError(
        string firstName, string lastName, string postalCode, string expectedError)
    {
        var inventory = LoginAsStandardUser();
        inventory.AddToCart(inventory.GetProducts()[0]);

        var information = inventory.OpenCart().Checkout()
            .Fill(new CustomerInfo(firstName, lastName, postalCode))
            .ContinueExpectingError();

        Assert.Multiple(() =>
        {
            Assert.That(information.ErrorMessage, Is.EqualTo(expectedError));
            Assert.That(information.IsStillOnInformationStep, Is.True);
        });
    }

    [Test]
    [Category("KnownDefect")]
    [AllureSeverity(SeverityLevel.critical)]
    [Description("TC-UI-07 / BUG-UI-01: an order must not be placed with an empty cart.")]
    public void Checkout_WithEmptyCart_IsBlocked()
    {
        var inventory = LoginAsStandardUser();
        Assert.That(inventory.CartCount, Is.Zero, "Precondition: cart is empty.");

        var cart = inventory.OpenCart();
        Assert.That(cart.GetItems(), Is.Empty);

        // Expected business behaviour: checkout is not possible with no items.
        // Actual: SauceDemo reaches the overview with a $0.00 total and Finish enabled. Excluded from the default run.
        var overview = cart.Checkout().Fill(TestDataFactory.Customer()).Continue();

        Assert.That(overview.GetSummary().Total, Is.GreaterThan(0m),
            "An order with an empty cart reached the overview step with total $0.00.");
    }
}
