using System.Globalization;
using System.Text.RegularExpressions;

namespace UiTests.Support;

/// <summary>
/// Extracts a monetary value from labels such as "$29.99", "Item total: $39.98" or "Tax: $3.20".
/// Uses decimal (not double) so that money arithmetic is exact.
/// </summary>
public static partial class PriceParser
{
    [GeneratedRegex(@"\$(?<amount>\d+(?:\.\d{1,2})?)")]
    private static partial Regex AmountPattern();

    public static decimal Parse(string text)
    {
        var match = AmountPattern().Match(text);
        if (!match.Success)
        {
            throw new FormatException($"No monetary amount found in '{text}'.");
        }

        return decimal.Parse(match.Groups["amount"].Value, NumberStyles.Number, CultureInfo.InvariantCulture);
    }
}
