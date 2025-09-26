namespace TestDbJournalProject.ProjectUnionReporting.Models;

public class FailReason
{
    public required long Id { get; set; }
    public string Name { get; set; }
    public bool IsGlobal { get; set; }
    public bool IsUnremovable { get; set; }
    public bool IsUnchangeable { get; set; }
    public bool IsStatsIgnored { get; set; }
    public bool IsSession { get; set; }
    public bool IsTest { get; set; }
}