namespace TestDbJournalProject.ProjectUnionReporting.Models;

public class Test
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public int? StatusId { get; set; }
    public required string? MethodName { get; set; }
    public required long ProjectId { get; set; }
    public required long SessionId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string? Env { get; set; }
    public string? Browser { get; set; }
    public required long? AuthorId { get; set; }
}