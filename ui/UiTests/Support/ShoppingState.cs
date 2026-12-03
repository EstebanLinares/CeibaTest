using UiTests.Models;
using UiTests.Pages;

namespace UiTests.Support;

/// <summary>
/// Data shared between the steps of one scenario. Reqnroll creates one instance per
/// scenario and injects it into every step class that asks for it.
/// </summary>
public sealed class ShoppingState
{
    public InventoryPage? Inventory { get; set; }

    public CartPage? Cart { get; set; }

    public CheckoutInformationPage? Information { get; set; }

    public CheckoutOverviewPage? Overview { get; set; }

    public IReadOnlyList<Product> Catalog { get; set; } = [];

    public List<Product> SelectedProducts { get; } = [];

    public Product? RemovedProduct { get; set; }

    public InventoryPage RequireInventory() =>
        Inventory ?? throw new InvalidOperationException("Log in first: no inventory page in this scenario.");

    public CartPage RequireCart() =>
        Cart ?? throw new InvalidOperationException("Open the cart first.");

    public CheckoutInformationPage RequireInformation() =>
        Information ?? throw new InvalidOperationException("Start the checkout first.");

    public CheckoutOverviewPage RequireOverview() =>
        Overview ?? throw new InvalidOperationException("Reach the checkout overview first.");
}
