namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;

public class CreateTestRequest
{
    public required string SID { get; set; }
    public required string ProjectName { get; set; }
    public required string TestName { get; set; }
    public required string MethodName { get; set; }
    public required string Environment { get; set; }
    public string? StartTime { get; set; }       
    public string? Browser { get; set; }          
}