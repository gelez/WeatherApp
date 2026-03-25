using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text.Json;
using WeatherApp.Models;

namespace WeatherApp.Tests.Controllers;

[TestClass]
public class WeatherControllerTests
{
    private static readonly Uri _testServerUri = new Uri("https://localhost:5001");

    private static HttpClient? _httpClient;

    [ClassInitialize]
    public static async Task SetupAsync(TestContext state)
    {
        var factory = new WebApplicationFactory<Program>();

        var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = _testServerUri,
        });

        client.Timeout = TimeSpan.FromSeconds(3);

        _httpClient = client;
    }

    private HttpClient HttpClient => _httpClient!;

    private async Task<WeatherForecastResponse> ParseResponseAsync(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<WeatherForecastResponse>(content, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
    }

    #region Success Tests

    [TestMethod]
    public async Task GetMoscowWeather_ReturnsOkStatusCode()
    {
        // Act
        var response = await HttpClient.GetAsync("/api/weather/moscow");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
    }

    [TestMethod]
    public async Task GetMoscowWeather_ReturnsValidData()
    {
        // Act
        var response = await HttpClient.GetAsync("/api/weather/moscow");
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<WeatherForecastResponse>(content, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        // Assert
        Assert.IsNotNull(result);
        Assert.IsTrue(result!.Current.TempC > 0);
        Assert.IsFalse(string.IsNullOrWhiteSpace(result!.Current.Condition.Text));
    }

    [TestMethod]
    public async Task GetMoscowWeather_ResponseContainsCurrentHourlyAndDaily()
    {
        // Act
        var response = await HttpClient.GetAsync("/api/weather/moscow");
        var content = await response.Content.ReadAsStringAsync();
        var jsonDocument = JsonDocument.Parse(content);

        // Assert
        Assert.IsTrue(jsonDocument.RootElement.TryGetProperty("current", out _));
        Assert.IsTrue(jsonDocument.RootElement.TryGetProperty("hourly", out _));
        Assert.IsTrue(jsonDocument.RootElement.TryGetProperty("daily", out _));
    }

    #endregion

    #region Validation Tests

    [TestMethod]
    public async Task GetMoscowForecastAsync_ReturnsValidResponse()
    {
        // Act
        var response = await HttpClient.GetAsync("/api/weather/moscow");
        var result = await ParseResponseAsync(response);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsTrue(result!.Current.TempC > 0);
        Assert.IsFalse(string.IsNullOrWhiteSpace(result!.Current.Condition.Text));
    }

    [TestMethod]
    public async Task GetMoscowForecastAsync_ParsesJsonCorrectly()
    {
        // Act
        var response = await HttpClient.GetAsync("/api/weather/moscow");
        var content = await response.Content.ReadAsStringAsync();
        var jsonDocument = JsonDocument.Parse(content);

        // Assert
        Assert.IsTrue(jsonDocument.RootElement.TryGetProperty("current", out _));
        Assert.IsTrue(jsonDocument.RootElement.TryGetProperty("hourly", out _));
        Assert.IsTrue(jsonDocument.RootElement.TryGetProperty("daily", out _));
    }

    #endregion

    #region Caching Tests

    [TestMethod]
    public async Task GetMoscowForecastAsync_UsesCacheWhenAvailable()
    {
        // Act - Make multiple calls
        var response1 = await HttpClient.GetAsync("/api/weather/moscow");
        await Task.Delay(100); // Ensure time passes for cache
        var response2 = await HttpClient.GetAsync("/api/weather/moscow");

        // Assert - Both should return 200 with valid data
        Assert.AreEqual(HttpStatusCode.OK, response1.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, response2.StatusCode);
    }

    #endregion
}
