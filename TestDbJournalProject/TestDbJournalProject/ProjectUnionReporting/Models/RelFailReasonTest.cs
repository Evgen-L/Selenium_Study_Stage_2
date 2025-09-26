namespace TestDbJournalProject.ProjectUnionReporting.Models;

public class RelFailReasonTest
{
    public required long Id { get; set; }
    public long FailReasonId { get; set; }
    public long TestId { get; set; }
    public string? Comment { get; set; }
}