namespace WorkshopRegistrationCA2.Models;

public static class WorkshopSchedule
{
    public static DateOnly TodayInDublin()
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Dublin");
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone));
    }

    //all six demo workshops take place on the next Saturday
    public static DateOnly NextSaturday(DateOnly today)
    {
        int days = ((int)DayOfWeek.Saturday - (int)today.DayOfWeek + 7) % 7;
        return today.AddDays(days == 0 ? 7 : days);
    }
}
