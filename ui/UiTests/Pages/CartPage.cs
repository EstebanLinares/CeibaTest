using OpenQA.Selenium;
using UiTests.Models;
using UiTests.Support;

namespace UiTests.Pages;

public sealed class CartPage : BasePage
{
    private static readonly By CartList = By.CssSelector(".cart_list");
    private static readonly By CartItem = By.CssSelector(".cart_item");
    private static readonly By ItemName = By.CssSelector(".inventory_item_name");
    private static readonly By ItemPrice = By.CssSelector(".inventory_item_price");
    private static readonly By RemoveButton = By.CssSelector("button.cart_button");
    private static readonly By CheckoutButton = By.Id("checkout");

    public CartPage(IWebDriver driver) : base(driver)
    {
        WaitForUrl("cart.html");
        WaitVisible(CartList);
    }

    public IReadOnlyList<Product> GetItems() =>
        Driver.FindElements(CartItem)
            .Select(item => new Product(
                item.FindElement(ItemName).Text,
                PriceParser.Parse(item.FindElement(ItemPrice).Text)))
            .ToList();

    public CartPage Remove(Product product)
    {
        var expectedCount = CartCount - 1;
        FindItem(product).FindElement(RemoveButton).Click();
        Wait.Until(d => d.FindElements(CartItem).All(item => item.FindElement(ItemName).Text != product.Name));
        WaitForCartCount(expectedCount);
        return this;
    }

    public CheckoutInformationPage Checkout()
    {
        Click(CheckoutButton);
        return new CheckoutInformationPage(Driver);
    }

    private IWebElement FindItem(Product product) =>
        Driver.FindElements(CartItem).Single(item => item.FindElement(ItemName).Text == product.Name);
}
