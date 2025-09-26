namespace TestDbJournalProject.ProjectUnionReporting.Models;

public class Token
{
    public required int Id { get; set; }
    public string Value { get; set; }
    public int VariantId { get; set; }
    public DateTime CreationTime { get; set; }
}