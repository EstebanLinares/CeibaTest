using ApiTests.Clients;

namespace ApiTests.Tests;

/// <summary>
/// Runs once before any API test. Restful Booker sleeps on Heroku; the first request can
/// take several seconds, which would distort the response-time assertions.
/// </summary>
[SetUpFixture]
public class WarmUp
{
    [OneTimeSetUp]
    public async Task WakeUpService()
    {
        using var client = new RestfulBookerClient();
        var response = await client.GetBookingIdsAsync("warm", "up");
        TestContext.Progress.WriteLine($"Warm-up request: {response.Status} in {response.Elapsed.TotalMilliseconds:F0} ms");
    }
}
