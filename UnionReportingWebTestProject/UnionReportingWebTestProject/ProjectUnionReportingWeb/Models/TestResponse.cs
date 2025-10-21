using UnionReportingWebTestProject.Core.Utils;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;

public class TestResponse
{
    public required string Duration { get; set; }
    public required string Method { get; set; }
    public required string Name { get; set; }
    public required string StartTime { get; set; }
    public string? EndTime { get; set; }
    public required string Status { get; set; }
    
    public override bool Equals(object? obj)
    {
        return obj is TestResponse other 
               && Name == other.Name 
               && Method == other.Method 
               && TestStatusUtility.Normalize(Status) == TestStatusUtility.Normalize(other.Status) 
               && StartTime == other.StartTime 
               && TimeUtil.TryCompareDates(EndTime, other.EndTime)
               && Duration == other.Duration;
    }
    
    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Method, Status, StartTime, EndTime, Duration);
    }
}