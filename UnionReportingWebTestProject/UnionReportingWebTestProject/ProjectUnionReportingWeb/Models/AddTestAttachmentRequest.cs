namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;

public class AddTestAttachmentRequest
{
    public required int TestId { get; set; }
    public required byte[] Content { get; set; }
    public required string ContentType { get; set; }
}