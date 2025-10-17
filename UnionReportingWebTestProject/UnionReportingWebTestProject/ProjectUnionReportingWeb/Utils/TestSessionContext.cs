using NLog.Targets;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Utils;

public static class TestSessionContext
{
    public static MemoryTarget Target;
    public static string CreatedProjectName { get; set; }
    public static string SID { get; set; } = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
    public static TestCreationData TestData { get; set; }
}