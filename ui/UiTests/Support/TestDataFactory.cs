using UiTests.Models;

namespace UiTests.Support;

public static class TestDataFactory
{
    public static CustomerInfo Customer()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];
        return new CustomerInfo($"Test{suffix}", $"Buyer{suffix}", "050001");
    }

    /// <summary>
    /// Picks <paramref name="count"/> distinct products at random. The seed is returned so a
    /// failing run can be reproduced exactly (it is written to the test output).
    /// </summary>
    public static IReadOnlyList<Product> PickDistinct(IReadOnlyList<Product> catalog, int count, int seed)
    {
        if (catalog.Count < count)
        {
            throw new ArgumentException($"Catalog has {catalog.Count} products, {count} requested.");
        }

        var random = new Random(seed);
        return catalog.OrderBy(_ => random.Next()).Take(count).ToList();
    }
}
