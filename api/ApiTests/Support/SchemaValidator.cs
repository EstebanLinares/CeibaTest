using System.Text.Json;
using Json.Schema;

namespace ApiTests.Support;

/// <summary>Validates response bodies against the JSON Schemas in the Schemas folder (structure + required fields + types).</summary>
public static class SchemaValidator
{
    public const string Booking = "booking.schema.json";
    public const string CreateBookingResponse = "create-booking-response.schema.json";

    private static readonly Lazy<IReadOnlyDictionary<string, JsonSchema>> Schemas = new(Load);

    public static IReadOnlyList<string> Validate(string json, string schemaName)
    {
        using var document = JsonDocument.Parse(json);
        var result = Schemas.Value[schemaName].Evaluate(
            document.RootElement,
            new EvaluationOptions { OutputFormat = OutputFormat.List });

        return result.IsValid
            ? []
            : (result.Details ?? [])
                .Where(d => d.Errors is { Count: > 0 })
                .SelectMany(d => d.Errors!.Select(e => $"{d.InstanceLocation}: {e.Value}"))
                .ToList();
    }

    private static IReadOnlyDictionary<string, JsonSchema> Load()
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "Schemas");
        // The referenced schema is built first so its $id is registered before the $ref is resolved.
        return new[] { Booking, CreateBookingResponse }
            .ToDictionary(name => name, name => JsonSchema.FromText(File.ReadAllText(Path.Combine(directory, name))));
    }
}
