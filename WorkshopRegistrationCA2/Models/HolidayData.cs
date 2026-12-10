using System.Text.Json.Serialization;

namespace WorkshopRegistrationCA2.Models;

public class HolidayData
{
    [JsonPropertyName("date")]
    public DateOnly Date { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("nationalHoliday")]
    public bool? NationalHoliday { get; set; }

    [JsonPropertyName("holidayTypes")]
    public string[]? HolidayTypes { get; set; }
}
