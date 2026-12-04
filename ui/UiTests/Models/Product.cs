namespace UiTests.Models;

public sealed record Product(string Name, decimal Price);

public sealed record OrderSummary(decimal ItemTotal, decimal Tax, decimal Total);

public sealed record CustomerInfo(string FirstName, string LastName, string PostalCode);
