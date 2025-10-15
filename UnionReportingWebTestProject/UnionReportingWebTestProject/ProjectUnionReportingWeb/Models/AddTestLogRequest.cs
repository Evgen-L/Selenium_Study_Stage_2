namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;

public class AddTestLogRequest
{
    public required int TestId { get; set; }
    public required string Content { get; set; }
    public bool IsException { get; set; }     
}