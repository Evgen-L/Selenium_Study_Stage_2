namespace TestDbJournalProject.ProjectUnionReporting.Models;

public class Test
{
    public required long Id { get; set; }
    public string Name { get; set; }
    public int? StatusId { get; set; }
    public string MethodName { get; set; }
    public long ProjectId { get; set; }
    public long SessionId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string Env { get; set; }
    public string? Browser { get; set; }
    public long? AuthorId { get; set; }
}