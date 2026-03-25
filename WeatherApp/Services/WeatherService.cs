using System.Net.Http.Json;
using Microsoft.Extensions.Caching.Memory;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private const string ApiKey = "fa8b3df74d4042b9aa7135114252304";
        private const string CacheKey = "MoscowWeather";

        public WeatherService(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;
        }

        public async Task<WeatherForecastResponse?> GetMoscowForecastAsync()
        {
            if (!_cache.TryGetValue(CacheKey, out WeatherForecastResponse? response))
            {
                try
                {
                    response = await _httpClient.GetFromJsonAsync<WeatherForecastResponse>($"http://api.weatherapi.com/v1/forecast.json?key={ApiKey}&q=Moscow&days=3");

                    if (response != null)
                    {
                        var cacheEntryOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromMinutes(30));
                        _cache.Set(CacheKey, response, cacheEntryOptions);
                    }
                }
                catch 
                {
                    // log error and maybe return error

                    response = null;
                }
            }

            return response;
        }
    }
}
