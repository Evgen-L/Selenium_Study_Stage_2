namespace TestDbJournalProject.ProjectUnionReporting.Models;

public class Session
{
    public required long Id { get; set; }
    public string SessionKey { get; set; }
    public DateTime CreatedTime { get; set; }
    public long BuildNumber { get; set; }
}