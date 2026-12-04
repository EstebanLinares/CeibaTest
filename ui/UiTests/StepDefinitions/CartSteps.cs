using OpenQA.Selenium;
using Reqnroll;
using UiTests.Pages;
using UiTests.Support;

namespace UiTests.StepDefinitions;

[Binding]
public sealed class CartSteps(IWebDriver driver, ShoppingState state, IReqnrollOutputHelper output)
{
    [When("I open the cart")]
    public void WhenIOpenTheCart() => state.Cart = new Header(driver).OpenCart();

    [Then("the cart counter shows {int}")]
    public void ThenTheCartCounterShows(int expected)
    {
        var header = new Header(driver);
        header.WaitForCartCount(expected);
        Assert.That(header.CartCount, Is.EqualTo(expected));
    }

    [Then("the cart contains exactly the selected products")]
    public void ThenTheCartContainsExactlyTheSelectedProducts() =>
        Assert.That(state.RequireCart().GetItems(), Is.EquivalentTo(state.SelectedProducts));

    [When("I remove the most expensive product from the cart")]
    public void WhenIRemoveTheMostExpensiveProduct()
    {
        // The product to remove is decided by price, read from the cart itself.
        var cart = state.RequireCart();
        var mostExpensive = cart.GetItems().MaxBy(p => p.Price)!;
        output.WriteLine($"Removing most expensive: {mostExpensive}");

        cart.Remove(mostExpensive);
        state.RemovedProduct = mostExpensive;
    }

    [Then("only the most expensive product was removed")]
    public void ThenOnlyTheMostExpensiveProductWasRemoved()
    {
        var expected = state.SelectedProducts.Where(p => p != state.RemovedProduct);
        Assert.That(state.RequireCart().GetItems(), Is.EquivalentTo(expected));
    }

    [Then("the cart has no products")]
    public void ThenTheCartHasNoProducts() =>
        Assert.Multiple(() =>
        {
            Assert.That(state.RequireCart().GetItems(), Is.Empty);
            Assert.That(new Header(driver).CartCount, Is.Zero);
        });

    [Then("the cart is empty")]
    public void ThenTheCartIsEmpty() => Assert.That(new Header(driver).CartCount, Is.Zero);
}
