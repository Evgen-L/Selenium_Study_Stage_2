using DescriptionAttribute = System.ComponentModel.DescriptionAttribute;

namespace TestDbJournalProject.ProjectUnionReporting.Models;

public class Project
{
    [Description("id")]
    public long Id { get; set; }
    
    [Description("name")]
    public string? Name { get; set; }
}