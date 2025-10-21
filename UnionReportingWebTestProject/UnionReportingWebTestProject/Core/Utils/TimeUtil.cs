using System.Globalization;

namespace UnionReportingWebTestProject.Core.Utils;

public static class TimeUtil
{
    public static bool TryCompareDates(string? dateText1, string? dateText2)
    {
        var normalizedDateText1 = NormalizeTime(dateText1); 
        var normalizedDateText2 = NormalizeTime(dateText2);
        
        if (DateTime.TryParse(normalizedDateText1, out var dateTime1) && DateTime.TryParse(NormalizeTime(normalizedDateText2), out var dateTime2))
        {
            return dateTime1 == dateTime2;
        }

        return normalizedDateText1.Trim() == normalizedDateText2.Trim();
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
    
    private static string NormalizeTime(string? time)
    {
        return string.IsNullOrEmpty(time) ? string.Empty : time;
    }
}