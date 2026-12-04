using System.Net;
using Allure.Net.Commons;
using Allure.NUnit.Attributes;
using ApiTests.Models;
using ApiTests.Support;

namespace ApiTests.Tests;

[TestFixture]
[Category("API")]
[AllureFeature("Booking lifecycle")]
public class BookingLifecycleTests : ApiTestBase
{
    [Test]
    [Category("Smoke")]
    [AllureSeverity(SeverityLevel.blocker)]
    [Category("TC-API-01")]
    [Description("TC-API-01: create, read, update, read again, delete and confirm deletion of a booking.")]
    public async Task Booking_FullLifecycle_CreateReadUpdateDelete()
    {
        var sent = BookingDataFactory.ValidBooking();

        // 1-2. Create and validate.
        var create = await AllureApi.Step("POST /booking", () => Client.CreateBookingAsync(sent));
        Assert.That(create.StatusCode, Is.EqualTo(HttpStatusCode.OK), create.ToString());

        var created = create.As<CreatedBooking>();
        TrackForCleanup(created.BookingId);
        var bookingId = created.BookingId;
        TestContext.WriteLine($"Created bookingid: {bookingId}");

        Assert.Multiple(() =>
        {
            AssertIsJson(create);
            AssertMatchesSchema(create, SchemaValidator.CreateBookingResponse);
            Assert.That(bookingId, Is.Positive);
            Assert.That(created.Booking, Is.EqualTo(sent), "Data received must match data sent.");
            AssertWithinResponseTime(create);
        });

        var search = await AllureApi.Step("GET /booking?firstname&lastname", () =>
            Client.GetBookingIdsAsync(sent.FirstName, sent.LastName));
        Assert.Multiple(() =>
        {
            Assert.That(search.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(search.As<List<BookingIdEntry>>().Select(b => b.BookingId), Does.Contain(bookingId),
                "The new booking must be findable by its guest name.");
        });

        // 3. Read by the generated id.
        var read = await AllureApi.Step($"GET /booking/{bookingId}", () => Client.GetBookingAsync(bookingId));
        Assert.Multiple(() =>
        {
            Assert.That(read.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            AssertMatchesSchema(read, SchemaValidator.Booking);
            Assert.That(read.As<Booking>(), Is.EqualTo(sent));
            AssertWithinResponseTime(read);
        });

        // 4. Update one field (plus the related one a real change of plans would touch).
        var updated = sent with { TotalPrice = sent.TotalPrice + 150, AdditionalNeeds = "Late checkout" };
        var update = await AllureApi.Step($"PUT /booking/{bookingId}", () => Client.UpdateBookingAsync(bookingId, updated, Token));
        Assert.Multiple(() =>
        {
            Assert.That(update.StatusCode, Is.EqualTo(HttpStatusCode.OK), update.ToString());
            AssertMatchesSchema(update, SchemaValidator.Booking);
            Assert.That(update.As<Booking>(), Is.EqualTo(updated));
            AssertWithinResponseTime(update);
        });

        // 5. Read again: the change must be persisted, not only echoed.
        var reread = await AllureApi.Step($"GET /booking/{bookingId} after update", () => Client.GetBookingAsync(bookingId));
        Assert.Multiple(() =>
        {
            Assert.That(reread.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(reread.As<Booking>(), Is.EqualTo(updated), "Update must be persisted.");
        });

        // 6. Delete. The API documents 201 Created for DELETE (see BUG-API-04 in documentation/defects-report.md).
        var delete = await AllureApi.Step($"DELETE /booking/{bookingId}", () => Client.DeleteBookingAsync(bookingId, Token));
        Assert.Multiple(() =>
        {
            Assert.That(delete.StatusCode, Is.EqualTo(HttpStatusCode.Created), delete.ToString());
            AssertWithinResponseTime(delete);
        });
        Untrack(bookingId);

        // 7. The booking must no longer exist.
        var afterDelete = await AllureApi.Step($"GET /booking/{bookingId} after delete", () => Client.GetBookingAsync(bookingId));
        Assert.That(afterDelete.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
