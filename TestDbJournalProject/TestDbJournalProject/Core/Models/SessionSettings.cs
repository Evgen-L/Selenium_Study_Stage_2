namespace TestDbJournalProject.Core.Models;

public class SessionSettings
{
    public required string HomeUrl { get; set; } 
    public string? Browser { get; set; } 
    public required DatabaseInfo DatabaseInfo { get; set; } 
    public required AuthorInfo AuthorInfo { get; set; } 
    public required ProjectInfo ProjectInfo { get; set; } 
}