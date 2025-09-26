namespace TestDbJournalProject.ProjectUnionReporting.Models;

public class Log
{
    public required long Id { get; set; }
    public string Content { get; set; }
    public bool IsException { get; set; }
    public long TestId { get; set; }
}