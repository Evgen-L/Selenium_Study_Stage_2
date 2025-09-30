using DescriptionAttribute = System.ComponentModel.DescriptionAttribute;

namespace TestDbJournalProject.ProjectUnionReporting.Models;

public class Session
{
    [Description("id")]
    public long Id { get; set; }
    
    [Description("session_key")]
    public string SessionKey { get; set; }
    
    [Description("created_time")]
    public DateTime CreatedTime { get; set; }
    
    [Description("build_number")]
    public long? BuildNumber { get; set; }
}