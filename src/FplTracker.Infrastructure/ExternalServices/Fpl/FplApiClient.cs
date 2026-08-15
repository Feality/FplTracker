using System.Net.Http.Json;
using FplTracker.Infrastructure.ExternalServices.Fpl.Dtos;

namespace FplTracker.Infrastructure.ExternalServices.Fpl;

public class FplApiClient : IFplApiClient
{
    private readonly HttpClient _httpClient;

    public FplApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<BootstrapStaticDto> GetBootstrapStaticAsync(CancellationToken ct = default)
    {
        return await GetAsync<BootstrapStaticDto>("bootstrap-static/", ct);
    }

    public async Task<List<FixtureDto>> GetFixturesAsync(CancellationToken ct = default)
    {
        return await GetAsync<List<FixtureDto>>("fixtures/", ct);
    }

    private async Task<T> GetAsync<T>(string requestUri, CancellationToken ct)
    {
        HttpResponseMessage response;
        try
        {
            response = await _httpClient.GetAsync(requestUri, ct);
        }
        catch (HttpRequestException ex)
        {
            throw new FplApiException($"Request to FPL API endpoint '{requestUri}' failed.", ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new FplApiException(
                $"FPL API endpoint '{requestUri}' returned status code {(int)response.StatusCode} ({response.StatusCode}).");
        }

        try
        {
            var result = await response.Content.ReadFromJsonAsync<T>(cancellationToken: ct);
            return result ?? throw new FplApiException($"FPL API endpoint '{requestUri}' returned an empty response body.");
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new FplApiException($"Failed to deserialize response from FPL API endpoint '{requestUri}'.", ex);
        }
    }
}
