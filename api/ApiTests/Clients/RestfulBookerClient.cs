using System.Diagnostics;
using ApiTests.Config;
using ApiTests.Models;
using RestSharp;

namespace ApiTests.Clients;

/// <summary>
/// Thin wrapper over RestSharp: one method per endpoint, no assertions inside.
/// Keeping assertions in the tests makes every validation visible where it is used.
/// </summary>
public sealed class RestfulBookerClient : IDisposable
{
    private readonly RestClient _client;
    private readonly string _host;

    public RestfulBookerClient()
    {
        var baseUri = new Uri(ApiSettings.BaseUrl);
        _host = baseUri.Host;
        _client = new RestClient(new RestClientOptions(baseUri) { Timeout = TimeSpan.FromSeconds(30) });
    }

    public Task<ApiResponse> CreateTokenAsync(string username, string password) =>
        SendAsync(Json("auth", Method.Post).AddJsonBody(new AuthRequest(username, password)));

    public async Task<string> GetTokenAsync()
    {
        var response = await CreateTokenAsync(ApiSettings.Username, ApiSettings.Password);
        return response.As<AuthResponse>().Token
               ?? throw new InvalidOperationException($"Authentication failed: {response}");
    }

    public Task<ApiResponse> CreateBookingAsync(object booking) =>
        SendAsync(Json("booking", Method.Post).AddJsonBody(booking));

    public Task<ApiResponse> GetBookingAsync(int id) =>
        SendAsync(Json($"booking/{id}", Method.Get));

    public Task<ApiResponse> GetBookingIdsAsync(string firstName, string lastName) =>
        SendAsync(Json("booking", Method.Get)
            .AddQueryParameter("firstname", firstName)
            .AddQueryParameter("lastname", lastName));

    public Task<ApiResponse> UpdateBookingAsync(int id, Booking booking, string? token) =>
        SendAsync(WithToken(Json($"booking/{id}", Method.Put).AddJsonBody(booking), token));

    public Task<ApiResponse> DeleteBookingAsync(int id, string? token) =>
        SendAsync(WithToken(new RestRequest($"booking/{id}", Method.Delete), token));

    public void Dispose() => _client.Dispose();

    private static RestRequest Json(string resource, Method method) =>
        new RestRequest(resource, method).AddHeader("Accept", "application/json");

    private RestRequest WithToken(RestRequest request, string? token) =>
        token is null ? request : request.AddCookie("token", token, "/", _host);

    private async Task<ApiResponse> SendAsync(RestRequest request)
    {
        var stopwatch = Stopwatch.StartNew();
        var response = await _client.ExecuteAsync(request);
        stopwatch.Stop();

        // RestSharp also flags 4xx/5xx as "Error"; only a missing status code means
        // the request never got an HTTP answer (DNS, timeout, connection reset).
        if (response.StatusCode == 0)
        {
            throw new HttpRequestException(
                $"{request.Method} {request.Resource} did not complete: {response.ErrorMessage}", response.ErrorException);
        }

        var result = new ApiResponse(response.StatusCode, response.Content ?? string.Empty, response.ContentType, stopwatch.Elapsed);
        TestContext.WriteLine($"{request.Method} {request.Resource} -> {result}");
        return result;
    }
}
