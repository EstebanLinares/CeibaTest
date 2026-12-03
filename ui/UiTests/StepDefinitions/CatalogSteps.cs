using Reqnroll;
using UiTests.Support;

namespace UiTests.StepDefinitions;

[Binding]
public sealed class CatalogSteps(ShoppingState state, IReqnrollOutputHelper output)
{
    [When("I sort the catalog by {string}")]
    public void WhenISortTheCatalogBy(string option) =>
        state.Catalog = state.RequireInventory().SortBy(option).GetProducts();

    [Then("the catalog is sorted by price in ascending order")]
    public void ThenTheCatalogIsSortedByPriceAscending() =>
        Assert.That(state.Catalog.Select(p => p.Price), Is.Ordered.Ascending);

    // Selection is driven by the prices read at runtime, never by fixed names or positions.
    [When("I add the cheapest product to the cart")]
    public void WhenIAddTheCheapestProduct() => Add(CurrentCatalog().MinBy(p => p.Price)!);

    [When("I add the most expensive product to the cart")]
    public void WhenIAddTheMostExpensiveProduct() => Add(CurrentCatalog().MaxBy(p => p.Price)!);

    [When("I add {int} different random products to the cart")]
    public void WhenIAddDifferentRandomProducts(int count)
    {
        // Random but reproducible: re-run with the logged seed to get the same products.
        var seed = Environment.TickCount;
        var products = TestDataFactory.PickDistinct(CurrentCatalog(), count, seed);
        output.WriteLine($"Seed {seed}. Selected: {string.Join(", ", products)}");

        foreach (var product in products)
        {
            Add(product);
        }
    }

    [Given("I have a product in the cart")]
    public void GivenIHaveAProductInTheCart() => Add(CurrentCatalog()[0]);

    private IReadOnlyList<Models.Product> CurrentCatalog()
    {
        if (state.Catalog.Count == 0)
        {
            state.Catalog = state.RequireInventory().GetProducts();
        }

        return state.Catalog;
    }

    private void Add(Models.Product product)
    {
        state.RequireInventory().AddToCart(product);
        state.SelectedProducts.Add(product);
        output.WriteLine($"Added to cart: {product}");
    }
}
