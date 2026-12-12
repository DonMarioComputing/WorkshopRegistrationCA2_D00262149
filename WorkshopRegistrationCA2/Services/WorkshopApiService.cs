using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using WorkshopRegistrationCA2.Models;

namespace WorkshopRegistrationCA2.Services;

public class WorkshopApiService
{
    private readonly HttpClient _client;
    private readonly string _weatherUrl;
    private readonly string _holidayUrl;

    //receive HttpClient through dependency injection instead of
    //creating a new client for every API request so it is easy to test
    public WorkshopApiService(HttpClient client, IConfiguration configuration)
    {
        _client = client;
        _weatherUrl = configuration["ApiSettings:WeatherUrl"]
            ?? "https://api.open-meteo.com/v1/forecast";
        _holidayUrl = configuration["ApiSettings:HolidayUrl"]
            ?? "https://nagerholidays.com/api/v4/Holidays";
    }

    //API 1: daily forecast for the same date and location as the workshop
    public async Task<ApiResult> GetWeatherAsync(DateOnly workshopDate)
    {
        try
        {
            string url = _weatherUrl + "?latitude=53.3331&longitude=-6.2489" +
                "&daily=temperature_2m_max,precipitation_probability_max" +
                "&temperature_unit=celsius&timezone=Europe%2FDublin&forecast_days=8";

            WeatherData? data = await _client.GetFromJsonAsync<WeatherData>(url);
            DailyWeather? daily = data?.Daily;
            if (daily?.Dates is null || daily.MaximumTemperatures is null ||
                daily.RainProbabilities is null)
                throw new InvalidDataException("Missing daily forecast.");

            string date = workshopDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            int index = Array.IndexOf(daily.Dates, date);

            if (index < 0 || index >= daily.MaximumTemperatures.Length ||
                index >= daily.RainProbabilities.Length ||
                daily.MaximumTemperatures[index] is not double temperature ||
                daily.RainProbabilities[index] is not int rain || rain < 0 || rain > 100)
                throw new InvalidDataException("No complete forecast for the workshop date.");

            string advice = rain >= 50 ? "Bring a raincoat or umbrella." :
                "Check the forecast again before travelling.";
            return new ApiResult(true, $"Forecast high: {temperature:0.0} °C. " +
                $"Maximum rain probability: {rain}%. {advice}");
        }
        //handle expected API errors, including connection failures,
        //timeouts, invalid JSON and incomplete response data
        catch (Exception ex) when (ex is HttpRequestException or JsonException or
                                   OperationCanceledException or InvalidDataException or
                                   NotSupportedException or InvalidOperationException or UriFormatException)
        {
            return new ApiResult(false, "Weather information is unavailable. " +
                "Please try loading the information again or check Open-Meteo later.");
        }
    }

    //API 2: public holidays for the year in which the workshop takes place
    public async Task<ApiResult> GetHolidayAsync(DateOnly workshopDate)
    {
        try
        {
            string url = $"{_holidayUrl.TrimEnd('/')}/IE/{workshopDate.Year}";
            HolidayData[]? holidays = await _client.GetFromJsonAsync<HolidayData[]>(url);
            if (holidays is null || holidays.Length == 0 || holidays.Any(h =>
                h is null || h.Date.Year != workshopDate.Year ||
                string.IsNullOrWhiteSpace(h.Name) || h.NationalHoliday is null ||
                h.HolidayTypes is null))
                throw new InvalidDataException("Missing or invalid holiday data.");

            //LINQ filters the response to include only national public holidays
            //to avoid separate looping holidays
            //sorting by date makes it easier to find the next public holiday
            var nationalHolidays = holidays.Where(h => h.NationalHoliday == true &&
                h.HolidayTypes!.Contains("Public")).OrderBy(h => h.Date).ToList();
            if (nationalHolidays.Count == 0)
                throw new InvalidDataException("No national public holiday data.");
            //check whether the workshop date matches a public holiday
            HolidayData? match = nationalHolidays.FirstOrDefault(h => h.Date == workshopDate);
            if (match is not null)
                return new ApiResult(true, $"Workshop date is a public holiday: {match.Name}. " +
                    "Check travel timetables and venue opening times.");
            //find the first public holiday occurring after the workshop date
            HolidayData? next = nationalHolidays.FirstOrDefault(h => h.Date > workshopDate);
            string nextMessage = next is null ? "No later national public holiday is listed for this year." :
                $"Next national public holiday: {next.Name} ({next.Date:dd MMM yyyy}).";
            return new ApiResult(true, "The workshop date is not listed as a national public holiday. " + nextMessage);
        }
        //handle expected public holiday API errors and return
        //a readable message instead of interrupting the registration
        catch (Exception ex) when (ex is HttpRequestException or JsonException or
                                   OperationCanceledException or InvalidDataException or
                                   NotSupportedException or InvalidOperationException or UriFormatException)
        {
            return new ApiResult(false, "Public holiday information is unavailable. " +
                "Please try loading the information again or check Nager.Holidays later.");
        }
    }
}
