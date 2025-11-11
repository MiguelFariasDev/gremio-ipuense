namespace GremioDeIpu.Application.Helper;

public static class WeekHelper
{
    public static DateTime GetWeekStartFromThursday(DateTime date)
    {
        date = date.Date;
        
        const DayOfWeek anchor = DayOfWeek.Thursday;

        int diff = (7 + (int)date.DayOfWeek - (int)anchor) % 7;
        var weekStart = date.AddDays(-diff);

        return weekStart;
    }

    public static DateTime GetWeekEndFromThursday(DateTime date)
    {
        var weekStart = GetWeekStartFromThursday(date);
        return weekStart.AddDays(6);
    }
}
