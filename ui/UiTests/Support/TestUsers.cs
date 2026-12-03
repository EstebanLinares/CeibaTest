using UiTests.Config;

namespace UiTests.Support;

public sealed record Credentials(string Username, string Password);

/// <summary>
/// Maps the business aliases used in the feature files to real credentials.
/// Credentials come from configuration (environment variables), never from Gherkin,
/// so they are not hard-coded in scenarios nor printed in the reports.
/// </summary>
public static class TestUsers
{
    private static readonly Dictionary<string, Func<Credentials>> Users = new(StringComparer.OrdinalIgnoreCase)
    {
        ["standard user"] = () => new(TestSettings.StandardUser, TestSettings.Password),
        ["locked out user"] = () => new(TestSettings.LockedOutUser, TestSettings.Password),
        ["standard user with a wrong password"] = () => new(TestSettings.StandardUser, $"{TestSettings.Password}-invalid"),
        ["user without username"] = () => new(string.Empty, TestSettings.Password),
    };

    public static Credentials Get(string alias) =>
        Users.TryGetValue(alias, out var credentials)
            ? credentials()
            : throw new ArgumentException($"Unknown test user '{alias}'. Known users: {string.Join(", ", Users.Keys)}.");
}
