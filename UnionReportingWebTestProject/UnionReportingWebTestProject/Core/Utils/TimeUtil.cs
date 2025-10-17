using System.Globalization;

namespace UnionReportingWebTestProject.Core.Utils;

public static class TimeUtil
{
    public static bool TryCompareDates(string dateText1, string dateText2)
    {
        if (DateTime.TryParse(dateText1, out var dateTime1) && DateTime.TryParse(dateText2, out var dateTime2))
        {
            return dateTime1 == dateTime2;
        }

        return dateText1.Trim() == dateText2.Trim();
    }
    
    public static string CalculateDuration(string startTime, string endTime, string timeFormat, string durationFormat)
    {
        var start = DateTime.ParseExact(startTime, timeFormat, CultureInfo.InvariantCulture);
        var end = DateTime.ParseExact(endTime, timeFormat, CultureInfo.InvariantCulture);
        var duration = end - start;
    
        return duration.ToString(durationFormat);
    }
    
    public static string GetCurrentTime(string timeFormat)
    {
        return DateTime.UtcNow.ToString(timeFormat, CultureInfo.InvariantCulture);
    }
}