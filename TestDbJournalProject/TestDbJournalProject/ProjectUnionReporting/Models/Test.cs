using DescriptionAttribute = System.ComponentModel.DescriptionAttribute;

namespace TestDbJournalProject.ProjectUnionReporting.Models;

public class Test
{
    [Description("id")]
    public long Id { get; set; }
    
    [Description("name")]
    public required string Name { get; set; }
    
    [Description("status_id")]
    public int? StatusId { get; set; }
    
    [Description("method_name")]
    public required string? MethodName { get; set; }
    
    [Description("project_id")]
    public required long ProjectId { get; set; }
    
    [Description("session_id")]
    public required long SessionId { get; set; }
    
    [Description("start_time")]
    public DateTime? StartTime { get; set; }
    
    [Description("end_time")]
    public DateTime? EndTime { get; set; }
    
    [Description("env")]
    public string? Env { get; set; }
    
    [Description("browser")]
    public string? Browser { get; set; }
    
    [Description("author_id")]
    public required long? AuthorId { get; set; }
}