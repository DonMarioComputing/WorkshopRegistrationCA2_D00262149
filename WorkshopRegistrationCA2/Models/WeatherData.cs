using System.Text.Json.Serialization;

namespace WorkshopRegistrationCA2.Models;

//contains arrays inside the daily object
public class WeatherData
{
    [JsonPropertyName("daily")]
    public DailyWeather? Daily { get; set; }
}

public class DailyWeather
{
    [JsonPropertyName("time")]
    public string[]? Dates { get; set; }

    [JsonPropertyName("temperature_2m_max")]
    public double?[]? MaximumTemperatures { get; set; }

    [JsonPropertyName("precipitation_probability_max")]
    public int?[]? RainProbabilities { get; set; }
}
