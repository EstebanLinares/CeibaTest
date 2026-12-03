using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UiTests.Models;
using UiTests.Support;

namespace UiTests.Pages;

public sealed class InventoryPage : BasePage
{
    private static readonly By Container = By.Id("inventory_container");
    private static readonly By Item = By.CssSelector(".inventory_item");
    private static readonly By ItemName = By.CssSelector(".inventory_item_name");
    private static readonly By ItemPrice = By.CssSelector(".inventory_item_price");
    private static readonly By ItemButton = By.CssSelector("button.btn_inventory");
    private static readonly By SortSelect = By.CssSelector(".product_sort_container");

    public InventoryPage(IWebDriver driver) : base(driver)
    {
    }

    public InventoryPage WaitUntilLoaded()
    {
        WaitForUrl("inventory.html");
        WaitVisible(Container);
        return this;
    }

    /// <summary>Reads the catalog as currently rendered (name and price of every product, in display order).</summary>
    public IReadOnlyList<Product> GetProducts() =>
        WaitAllVisible(Item)
            .Select(item => new Product(
                item.FindElement(ItemName).Text,
                PriceParser.Parse(item.FindElement(ItemPrice).Text)))
            .ToList();

    /// <summary>Sorts by the option text shown to the user, e.g. "Price (low to high)".</summary>
    public InventoryPage SortBy(string visibleText)
    {
        new SelectElement(WaitVisible(SortSelect)).SelectByText(visibleText);
        Wait.Until(d => new SelectElement(d.FindElement(SortSelect)).SelectedOption.Text == visibleText);
        return this;
    }

    /// <summary>
    /// Adds a product located by the name read at runtime (never a hard-coded name or index)
    /// and waits until its button switches to "Remove".
    /// </summary>
    public InventoryPage AddToCart(Product product)
    {
        var expectedCount = CartCount + 1;
        FindItem(product).FindElement(ItemButton).Click();
        Wait.Until(_ => FindItem(product).FindElement(ItemButton).Text.Equals("Remove", StringComparison.OrdinalIgnoreCase));
        WaitForCartCount(expectedCount);
        return this;
    }

    private IWebElement FindItem(Product product) =>
        Driver.FindElements(Item).Single(item => item.FindElement(ItemName).Text == product.Name);
}
