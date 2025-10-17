namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Utils;

public class TestCreationData
{
    public string TestName { get; set; }
    public string MethodName { get; set; } 
    public string Environment { get; set; }
    public string Status { get; set; }
    public string StartTime { get; set; }
    public string EndTime { get; set; }
    public string LogContent { get; set; }
    public byte[] Screenshot { get; set; }
}