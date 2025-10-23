using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models.TestData;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Configs.Models;

public class SessionSettings
{
    public required string HomeUrl { get; set; } 
    public required string RequestUrl { get; set; }
    public required AccessData AccessData { get; set; }
    public required CookiesData CookiesData { get; set; }
}