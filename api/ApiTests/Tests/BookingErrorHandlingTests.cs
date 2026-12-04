using System.Net;
using Allure.Net.Commons;
using Allure.NUnit.Attributes;
using ApiTests.Config;
using ApiTests.Models;
using ApiTests.Support;

namespace ApiTests.Tests;

[TestFixture]
[Category("API")]
[AllureFeature("Error handling")]
public class BookingErrorHandlingTests : ApiTestBase
{
    private const int NonExistentId = 999_999_999;

    [Test]
    [AllureSeverity(SeverityLevel.normal)]
    [Category("TC-API-02")]
    [Description("TC-API-02: reading a booking that does not exist returns 404.")]
    public async Task GetBooking_NonExistentId_Returns404()
    {
        var response = await Client.GetBookingAsync(NonExistentId);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    [AllureSeverity(SeverityLevel.critical)]
    [Category("TC-API-03")]
    [Description("TC-API-03: updating without a token is rejected and the booking is left unchanged.")]
    public async Task UpdateBooking_WithoutToken_Returns403AndKeepsData()
    {
        var (id, original) = await GivenAnExistingBooking();

        var response = await Client.UpdateBookingAsync(id, original with { FirstName = "Hacked" }, token: null);
        var current = await Client.GetBookingAsync(id);

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
            Assert.That(current.As<Booking>(), Is.EqualTo(original), "Booking must not change.");
        });
    }

    [Test]
    [AllureSeverity(SeverityLevel.critical)]
    [Category("TC-API-04")]
    [Description("TC-API-04: updating with an invalid token is rejected.")]
    public async Task UpdateBooking_WithInvalidToken_Returns403()
    {
        var (id, original) = await GivenAnExistingBooking();

        var response = await Client.UpdateBookingAsync(id, original with { TotalPrice = 1 }, token: "invalid-token");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    [Test]
    [AllureSeverity(SeverityLevel.critical)]
    [Category("TC-API-05")]
    [Description("TC-API-05: deleting without a token is rejected and the booking still exists.")]
    public async Task DeleteBooking_WithoutToken_Returns403AndKeepsBooking()
    {
        var (id, _) = await GivenAnExistingBooking();

        var response = await Client.DeleteBookingAsync(id, token: null);
        var current = await Client.GetBookingAsync(id);

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
            Assert.That(current.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Booking must still exist.");
        });
    }

    [Test]
    [AllureSeverity(SeverityLevel.normal)]
    [Category("TC-API-06")]
    [Description("TC-API-06: invalid credentials do not produce a token.")]
    public async Task CreateToken_WithInvalidCredentials_ReturnsNoToken()
    {
        var response = await Client.CreateTokenAsync(ApiSettings.Username, "wrong-password");
        var body = response.As<AuthResponse>();

        Assert.Multiple(() =>
        {
            Assert.That(body.Token, Is.Null);
            Assert.That(body.Reason, Is.EqualTo("Bad credentials"));
        });
    }

    // ---- Known defects: excluded from the default run (filter TestCategory!=KnownDefect) ----

    [Test]
    [Category("KnownDefect")]
    [AllureSeverity(SeverityLevel.normal)]
    [Category("TC-API-07")]
    [Description("TC-API-07 (BUG-API-03): invalid credentials must return 401, not 200.")]
    public async Task CreateToken_WithInvalidCredentials_Returns401()
    {
        var response = await Client.CreateTokenAsync(ApiSettings.Username, "wrong-password");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized), response.ToString());
    }

    [Test]
    [Category("KnownDefect")]
    [AllureSeverity(SeverityLevel.critical)]
    [Category("TC-API-08")]
    [Description("TC-API-08 (BUG-API-01): a booking without required fields must be rejected with 400, not 500.")]
    public async Task CreateBooking_MissingRequiredFields_Returns400()
    {
        var response = await Client.CreateBookingAsync(new { firstname = "OnlyName" });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.ToString());
    }

    [Test]
    [Category("KnownDefect")]
    [AllureSeverity(SeverityLevel.critical)]
    [Category("TC-API-09")]
    [Description("TC-API-09 (BUG-API-02): a booking whose checkout is before its checkin must be rejected.")]
    public async Task CreateBooking_CheckoutBeforeCheckin_IsRejected()
    {
        var valid = BookingDataFactory.ValidBooking();
        var invalid = valid with
        {
            BookingDates = new BookingDates(valid.BookingDates.CheckOut, valid.BookingDates.CheckIn)
        };

        var response = await Client.CreateBookingAsync(invalid);
        if (response.StatusCode == HttpStatusCode.OK)
        {
            TrackForCleanup(response.As<CreatedBooking>().BookingId);
        }

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.ToString());
    }
}
