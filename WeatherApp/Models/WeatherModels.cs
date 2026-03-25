using System.Text.Json.Serialization;

namespace WeatherApp.Models;

public class WeatherForecastResponse
{
    [JsonPropertyName("current")]
    public CurrentWeather Current { get; set; }

    [JsonPropertyName("forecast")]
    public ForecastData Forecast { get; set; }
}

public class CurrentWeather
{
    [JsonPropertyName("temp_c")]
    public double TempC { get; set; }
    [JsonPropertyName("condition")]
    public Condition Condition { get; set; }
}

public class Condition
{
    [JsonPropertyName("text")]
    public string? Text { get; set; }
    [JsonPropertyName("icon")]
    public string? Icon { get; set; }
}

public class ForecastData
{
    [JsonPropertyName("forecastday")]
    public List<ForecastDay>? Days { get; set; }
}

public class ForecastDay
{
    [JsonPropertyName("date")]
    public string? Date { get; set; }
    [JsonPropertyName("day")]
    public DayDetails? Day { get; set; }
    [JsonPropertyName("hour")]
    public List<HourDetails>? Hours { get; set; }
}

public class DayDetails
{
    [JsonPropertyName("maxtemp_c")]
    public double? MaxTempC { get; set; }
    [JsonPropertyName("mintemp_c")]
    public double? MinTempC { get; set; }
    [JsonPropertyName("condition")]
    public Condition? Condition { get; set; }
}

public class HourDetails
{
    [JsonPropertyName("time")]
    public string? Time { get; set; }
    [JsonPropertyName("temp_c")]
    public double? TempC { get; set; }
    [JsonPropertyName("condition")]
    public Condition? Condition { get; set; }
}
