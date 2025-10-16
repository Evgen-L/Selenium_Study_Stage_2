namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;

public class TestResponse
{
    public required string Duration { get; set; }
    public required string Method { get; set; }
    public required string Name { get; set; }
    public required string StartTime { get; set; }
    public required string EndTime { get; set; }
    public required string Status { get; set; }
}