using Allure.Net.Commons;
using Allure.NUnit.Attributes;
using UiTests.Models;
using UiTests.Pages;
using UiTests.Support;

namespace UiTests.Tests;

[TestFixture]
[Category("UI")]
[AllureFeature("Flow 1 - Dynamic selection and purchase")]
public class PurchaseFlowTests : UiTestBase
{
    [Test]
    [Category("Smoke")]
    [AllureSeverity(SeverityLevel.blocker)]
    [Description("TC-UI-01: buy the cheapest and the most expensive product and verify Item total + Tax = Total.")]
    public void Purchase_CheapestAndMostExpensiveProducts_TotalsAreConsistent()
    {
        var inventory = LoginAsStandardUser();

        var catalog = AllureApi.Step("Sort catalog by Price (low to high)", () =>
            inventory.SortBy(InventoryPage.SortPriceLowToHigh).GetProducts());

        Assert.That(catalog.Select(p => p.Price), Is.Ordered.Ascending,
            "Catalog must be displayed in ascending price order after sorting.");

        // Selection is driven by the prices read at runtime, not by fixed names or positions.
        var cheapest = catalog.MinBy(p => p.Price)!;
        var mostExpensive = catalog.MaxBy(p => p.Price)!;
        TestContext.WriteLine($"Cheapest: {cheapest}. Most expensive: {mostExpensive}.");

        AllureApi.Step("Add cheapest and most expensive products", () =>
        {
            inventory.AddToCart(cheapest).AddToCart(mostExpensive);
        });
        Assert.That(inventory.CartCount, Is.EqualTo(2), "Cart badge after adding two products.");

        var overview = inventory.OpenCart().Checkout().Fill(TestDataFactory.Customer()).Continue();
        var summary = overview.GetSummary();
        TestContext.WriteLine($"Order summary: {summary}");

        var expectedProducts = new[] { cheapest, mostExpensive };
        var expectedItemTotal = expectedProducts.Sum(p => p.Price);

        AllureApi.Step("Validate totals: Item total + Tax = Total", () =>
        {
            Assert.Multiple(() =>
            {
                Assert.That(overview.GetItems(), Is.EquivalentTo(expectedProducts),
                    "Overview must list exactly the selected products with their catalog prices.");
                Assert.That(summary.ItemTotal, Is.EqualTo(expectedItemTotal),
                    "Item total must equal the sum of the selected product prices.");
                Assert.That(summary.Tax, Is.GreaterThan(0m), "Tax must be a positive amount.");
                Assert.That(summary.ItemTotal + summary.Tax, Is.EqualTo(summary.Total),
                    "Business rule: Subtotal + Tax = Total.");
            });
        });

        var complete = overview.Finish();

        Assert.Multiple(() =>
        {
            Assert.That(complete.IsOnCompletePage, Is.True, "Must land on the order confirmation page.");
            Assert.That(complete.HeaderText, Is.EqualTo("Thank you for your order!"));
            Assert.That(complete.BodyText, Does.Contain("Your order has been dispatched"));
            Assert.That(complete.CartCount, Is.Zero, "Cart must be empty after a completed purchase.");
        });
    }
}
