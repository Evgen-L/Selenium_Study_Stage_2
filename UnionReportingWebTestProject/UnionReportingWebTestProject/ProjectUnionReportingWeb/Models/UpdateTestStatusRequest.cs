namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;

public class UpdateTestStatusRequest
{
    public required int TestId { get; set; }
    public required string Status { get; set; }
    public string? EndTime { get; set; }         
}