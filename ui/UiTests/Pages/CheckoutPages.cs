using OpenQA.Selenium;
using UiTests.Models;
using UiTests.Support;

namespace UiTests.Pages;

/// <summary>Checkout step one: customer information form.</summary>
public sealed class CheckoutInformationPage : BasePage
{
    private static readonly By FirstName = By.Id("first-name");
    private static readonly By LastName = By.Id("last-name");
    private static readonly By PostalCode = By.Id("postal-code");
    private static readonly By ContinueButton = By.Id("continue");
    private static readonly By Error = By.CssSelector("[data-test='error']");

    public CheckoutInformationPage(IWebDriver driver) : base(driver)
    {
        WaitForUrl("checkout-step-one.html");
        WaitVisible(ContinueButton);
    }

    public CheckoutInformationPage Fill(CustomerInfo customer)
    {
        Type(FirstName, customer.FirstName);
        Type(LastName, customer.LastName);
        Type(PostalCode, customer.PostalCode);
        return this;
    }

    public CheckoutOverviewPage Continue()
    {
        Click(ContinueButton);
        return new CheckoutOverviewPage(Driver);
    }

    /// <summary>
    /// Clicks Continue without assuming where the application goes next, and waits until
    /// there is an outcome (navigation to the overview or a validation error). Checking the
    /// URL right after the click would race with the navigation.
    /// </summary>
    public void Submit()
    {
        Click(ContinueButton);
        Wait.Until(d => IsOnOverviewStep || d.FindElements(Error).Any(e => e.Displayed));
    }

    /// <summary>Clicks Continue expecting the form to be rejected; stays on the same page.</summary>
    public CheckoutInformationPage ContinueExpectingError()
    {
        Click(ContinueButton);
        WaitVisible(Error);
        return this;
    }

    public string ErrorMessage => WaitVisible(Error).Text;

    public bool IsOnOverviewStep => Driver.Url.Contains("checkout-step-two.html", StringComparison.OrdinalIgnoreCase);

    public bool IsStillOnInformationStep => Driver.Url.Contains("checkout-step-one.html", StringComparison.OrdinalIgnoreCase);
}

/// <summary>Checkout step two: order overview with item total, tax and total.</summary>
public sealed class CheckoutOverviewPage : BasePage
{
    private static readonly By CartItem = By.CssSelector(".cart_item");
    private static readonly By ItemName = By.CssSelector(".inventory_item_name");
    private static readonly By ItemPrice = By.CssSelector(".inventory_item_price");
    private static readonly By SubtotalLabel = By.CssSelector(".summary_subtotal_label");
    private static readonly By TaxLabel = By.CssSelector(".summary_tax_label");
    private static readonly By TotalLabel = By.CssSelector(".summary_total_label");
    private static readonly By FinishButton = By.Id("finish");

    public CheckoutOverviewPage(IWebDriver driver) : base(driver)
    {
        WaitForUrl("checkout-step-two.html");
        WaitVisible(TotalLabel);
    }

    public IReadOnlyList<Product> GetItems() =>
        Driver.FindElements(CartItem)
            .Select(item => new Product(
                item.FindElement(ItemName).Text,
                PriceParser.Parse(item.FindElement(ItemPrice).Text)))
            .ToList();

    public OrderSummary GetSummary() => new(
        PriceParser.Parse(WaitVisible(SubtotalLabel).Text),
        PriceParser.Parse(WaitVisible(TaxLabel).Text),
        PriceParser.Parse(WaitVisible(TotalLabel).Text));

    public CheckoutCompletePage Finish()
    {
        Click(FinishButton);
        return new CheckoutCompletePage(Driver);
    }
}

/// <summary>Order confirmation page.</summary>
public sealed class CheckoutCompletePage : BasePage
{
    private static readonly By Header = By.CssSelector(".complete-header");
    private static readonly By Text = By.CssSelector(".complete-text");

    public CheckoutCompletePage(IWebDriver driver) : base(driver)
    {
        WaitForUrl("checkout-complete.html");
        WaitVisible(Header);
    }

    public string HeaderText => WaitVisible(Header).Text;

    public string BodyText => WaitVisible(Text).Text;

    public bool IsOnCompletePage => Driver.Url.Contains("checkout-complete.html", StringComparison.OrdinalIgnoreCase);
}
