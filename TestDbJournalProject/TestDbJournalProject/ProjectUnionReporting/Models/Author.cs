using DescriptionAttribute = System.ComponentModel.DescriptionAttribute;

namespace TestDbJournalProject.ProjectUnionReporting.Models;

public class Author
{
    [Description("id")]
    public long Id { get; set; }
    
    [Description("name")]
    public string Name { get; set; }
    
    [Description("login")]
    public string Login { get; set; }
    
    [Description("email")]
    public string Email { get; set; }
}