using UnionReportingWebTestProject.Core.Utils;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;

public class TestDetails
{
    public required string ProjectName { get; set; }
    public required string TestName { get; set; }
    public required string MethodName { get; set; }
    public required string Status { get; set; }
    public required string StartTime { get; set; }
    public required string EndTime { get; set; }
    public required string Duration { get; set; }
    public required string Environment { get; set; }
    public required string Logs { get; set; }
    public required byte[] Screenshot { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is TestDetails other 
               && ProjectName.Equals(other.ProjectName)
               && TestName.Equals(other.TestName)
               && MethodName.Equals(other.MethodName)
               && Status.Equals(other.Status)
               && TimeUtil.TryCompareDates(StartTime, other.StartTime)
               && TimeUtil.TryCompareDates(EndTime, other.EndTime)
               && Environment.Equals(other.Environment)
               && LogsUtility.NormalizeLogs(Logs).Equals(LogsUtility.NormalizeLogs(other.Logs))
               && Screenshot.SequenceEqual(other.Screenshot);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(ProjectName);
        hash.Add(TestName);
        hash.Add(MethodName);
        hash.Add(Status);
        hash.Add(StartTime);
        hash.Add(EndTime);
        hash.Add(Duration);
        hash.Add(Environment);
        hash.Add(Logs);
        hash.Add(Screenshot.Length);
        return hash.ToHashCode();
    }
}