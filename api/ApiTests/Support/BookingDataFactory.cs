using ApiTests.Models;

namespace ApiTests.Support;

/// <summary>Builds unique, valid booking payloads so parallel or repeated runs never collide.</summary>
public static class BookingDataFactory
{
    public static Booking ValidBooking()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var checkIn = DateTime.UtcNow.Date.AddDays(Random.Shared.Next(10, 60));

        return new Booking(
            FirstName: $"Qa{suffix}",
            LastName: $"Ceiba{suffix}",
            TotalPrice: Random.Shared.Next(100, 1000),
            DepositPaid: true,
            BookingDates: new BookingDates(checkIn.ToString("yyyy-MM-dd"), checkIn.AddDays(3).ToString("yyyy-MM-dd")),
            AdditionalNeeds: "Breakfast");
    }
}
