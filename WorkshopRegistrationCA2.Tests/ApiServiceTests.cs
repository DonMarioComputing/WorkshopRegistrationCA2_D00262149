using System.Net;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WorkshopRegistrationCA2.Services;

namespace WorkshopRegistrationCA2.Tests;

[TestClass]
public class ApiServiceTests
{
    
    //use simulated HTTP responses so that unit tests do not depend
    //on internet or changing live API data
    private static WorkshopApiService CreateService(HttpClient client)
        => new(client, new ConfigurationBuilder().Build());

    [TestMethod]
    public async Task Weather_UsesMatchingWorkshopDate()
    {
        string json = """
            {"daily":{"time":["2026-12-11","2026-12-12"],
            "temperature_2m_max":[8,12],"precipitation_probability_max":[10,80]}}
            """;
        using var client = new HttpClient(new FakeHandler(HttpStatusCode.OK, json));
        var result = await CreateService(client).GetWeatherAsync(new DateOnly(2026, 12, 12));
        Assert.IsTrue(result.Success);
        StringAssert.Contains(result.Message, "80%");
        StringAssert.Contains(result.Message, "umbrella");
    }

    [TestMethod]
    public async Task Weather_MissingForecast_ReturnsError()
    {
        using var client = new HttpClient(new FakeHandler(HttpStatusCode.OK, "{}"));
        var result = await CreateService(client).GetWeatherAsync(new DateOnly(2026, 12, 12));
        Assert.IsFalse(result.Success);
    }
    
    [TestMethod]
    public async Task Weather_InvalidJson_ReturnsError()
    {
        using var client = new HttpClient(
            new FakeHandler(HttpStatusCode.OK, "invalid json"));
        var result = await CreateService(client)
            .GetWeatherAsync(new DateOnly(2026, 12, 12));

        Assert.IsFalse(result.Success);
    }

    [TestMethod]
    public async Task Weather_InvalidRainProbability_ReturnsError()
    {
        string json = """
            {
              "daily": {
                "time": ["2026-12-12"],
                "temperature_2m_max": [12],
                "precipitation_probability_max": [101]
              }
            }
            """;

        using var client = new HttpClient(
            new FakeHandler(HttpStatusCode.OK, json));
        var result = await CreateService(client)
            .GetWeatherAsync(new DateOnly(2026, 12, 12));

        Assert.IsFalse(result.Success);
    }

    [TestMethod]
    public async Task Weather_DateNotAvailable_ReturnsError()
    {
        string json = """
            {
              "daily": {
                "time": ["2026-12-11"],
                "temperature_2m_max": [10],
                "precipitation_probability_max": [20]
              }
            }
            """;

        using var client = new HttpClient(
            new FakeHandler(HttpStatusCode.OK, json));
        var result = await CreateService(client)
            .GetWeatherAsync(new DateOnly(2026, 12, 12));

        Assert.IsFalse(result.Success);
    }

    [TestMethod]
    public async Task Holiday_EmptyResponse_ReturnsError()
    {
        using var client = new HttpClient(
            new FakeHandler(HttpStatusCode.OK, "[]"));
        var result = await CreateService(client)
        .GetHolidayAsync(new DateOnly(2026, 12, 12));

        Assert.IsFalse(result.Success);
    }

    [TestMethod]
    public async Task Holiday_MatchingDate_ReturnsHolidayName()
    {
        string json = """
            [{"date":"2026-12-26","name":"St. Stephen's Day","nationalHoliday":true,"holidayTypes":["Public"]}]
            """;
        using var client = new HttpClient(new FakeHandler(HttpStatusCode.OK, json));
        var result = await CreateService(client).GetHolidayAsync(new DateOnly(2026, 12, 26));
        Assert.IsTrue(result.Success);
        StringAssert.Contains(result.Message, "St. Stephen's Day");
    }

    [TestMethod]
    public async Task Holiday_NormalDate_ReturnsNextHoliday()
    {
        string json = """
            [{"date":"2026-12-25","name":"Christmas Day","nationalHoliday":true,"holidayTypes":["Public"]}]
            """;
        using var client = new HttpClient(new FakeHandler(HttpStatusCode.OK, json));
        var result = await CreateService(client).GetHolidayAsync(new DateOnly(2026, 12, 12));
        Assert.IsTrue(result.Success);
        StringAssert.Contains(result.Message, "not listed");
        StringAssert.Contains(result.Message, "Christmas Day");
    }

    [TestMethod]
    public async Task Holiday_NoLaterHoliday_ReturnsInformation()
    {
        string json = """
            [{
              "date": "2026-12-25",
              "name": "Christmas Day",
              "nationalHoliday": true,
              "holidayTypes": ["Public"]
            }]
            """;

        using var client = new HttpClient(
            new FakeHandler(HttpStatusCode.OK, json));
        var result = await CreateService(client)
            .GetHolidayAsync(new DateOnly(2026, 12, 31));

        Assert.IsTrue(result.Success);

        StringAssert.Contains(
            result.Message, "No later national public holiday");
    }

    [TestMethod]
    public async Task FailedHttpRequest_ReturnsErrorsForBothApis()
    {
        using var client = new HttpClient(new FakeHandler(HttpStatusCode.ServiceUnavailable, ""));
        var service = CreateService(client);
        var date = new DateOnly(2026, 12, 12);
        Assert.IsFalse((await service.GetWeatherAsync(date)).Success);
        Assert.IsFalse((await service.GetHolidayAsync(date)).Success);
    }

    [TestMethod]
    public async Task Holiday_InvalidJson_ReturnsError()
    {
        using var client = new HttpClient(new FakeHandler(HttpStatusCode.OK, "not json"));
        var result = await CreateService(client).GetHolidayAsync(new DateOnly(2026, 12, 12));
        Assert.IsFalse(result.Success);
    }

    //verify that a weather API failure does not prevent
    //the public holiday API from returning information

    [TestMethod]
    public async Task OneProviderFails_OtherStillReturnsInformation()
    {
        using var client = new HttpClient(new SplitProviderHandler());
        var service = CreateService(client);
        var date = new DateOnly(2026, 12, 12);
        var results = await Task.WhenAll(service.GetWeatherAsync(date), service.GetHolidayAsync(date));
        Assert.IsFalse(results[0].Success);
        Assert.IsTrue(results[1].Success);
    }

    //simulate one API failing while the other returns valid data
    //to tests whether the two API services operate independently
    private sealed class SplitProviderHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (request.RequestUri?.Host == "api.open-meteo.com")
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                    [{"date":"2026-12-25","name":"Christmas Day","nationalHoliday":true,"holidayTypes":["Public"]}]
                    """, Encoding.UTF8, "application/json")
            });
        }
    }

    //FakeHandler replaces real HTTP requests with predefined responses
    //to allow successful and unsuccessful API responses to be tested
    private sealed class FakeHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode status;
        private readonly string json;

        public FakeHandler(HttpStatusCode status, string json)
        {
            this.status = status;
            this.json = json;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
        }
    }
}
