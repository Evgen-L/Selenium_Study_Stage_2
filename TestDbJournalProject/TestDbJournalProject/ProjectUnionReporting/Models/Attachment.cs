namespace TestDbJournalProject.ProjectUnionReporting.Models;

public class Attachment
{
    public required long Id { get; set; }
    public byte[] Content { get; set; }
    public string ContentType { get; set; }
    public long TestId { get; set; }
}