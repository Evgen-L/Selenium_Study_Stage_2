namespace TestJsonPlaceholderApiProject.Core.Models;

public class SessionSettings
{
    public required string HomeUrl { get; set; } 
    public int SpecificPostId { get; set; } 
    public int SpecificNonExistentPostId { get; set; } 
    public required string EmptyBodySymbol { get; set; } 
    public required string ContentJsonType { get; set; } 
}