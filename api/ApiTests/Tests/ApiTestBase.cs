using System.Net;
using ApiTests.Clients;
using ApiTests.Config;
using ApiTests.Models;
using ApiTests.Support;
using Allure.NUnit;

namespace ApiTests.Tests;

/// <summary>
/// Each test gets its own client and token. Every booking a test creates is tracked and
/// deleted in TearDown, even when the test fails halfway, so no data is left behind.
/// </summary>
[AllureNUnit]
public abstract class ApiTestBase
{
    private readonly List<int> _createdBookingIds = [];

    protected RestfulBookerClient Client { get; private set; } = null!;

    protected string Token { get; private set; } = null!;

    [SetUp]
    public async Task CreateClient()
    {
        Client = new RestfulBookerClient();
        Token = await Client.GetTokenAsync();
    }

    [TearDown]
    public async Task CleanUpAndDispose()
    {
        try
        {
            foreach (var id in _createdBookingIds)
            {
                var response = await Client.DeleteBookingAsync(id, Token);
                TestContext.WriteLine($"Teardown: booking {id} -> {response.Status}");
            }
        }
        finally
        {
            _createdBookingIds.Clear();
            Client.Dispose();
        }
    }

    /// <summary>Registers a booking for cleanup. Call it as soon as the id is known.</summary>
    protected void TrackForCleanup(int bookingId) => _createdBookingIds.Add(bookingId);

    /// <summary>Marks a booking as already deleted by the test itself.</summary>
    protected void Untrack(int bookingId) => _createdBookingIds.Remove(bookingId);

    /// <summary>Creates a booking as a precondition (not under test) and tracks it for cleanup.</summary>
    protected async Task<(int Id, Booking Booking)> GivenAnExistingBooking()
    {
        var booking = BookingDataFactory.ValidBooking();
        var response = await Client.CreateBookingAsync(booking);
        Assume.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"Precondition failed: {response}");

        var id = response.As<CreatedBooking>().BookingId;
        TrackForCleanup(id);
        return (id, booking);
    }

    protected static void AssertWithinResponseTime(ApiResponse response) =>
        Assert.That(response.Elapsed, Is.LessThanOrEqualTo(ApiSettings.MaxResponseTime),
            $"Response time budget is {ApiSettings.MaxResponseTime.TotalMilliseconds} ms.");

    protected static void AssertMatchesSchema(ApiResponse response, string schema) =>
        Assert.That(SchemaValidator.Validate(response.Body, schema), Is.Empty, $"Body must match {schema}.");

    protected static void AssertIsJson(ApiResponse response) =>
        Assert.That(response.ContentType, Does.StartWith("application/json"));
}
