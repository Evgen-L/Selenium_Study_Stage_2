namespace TestDbJournalProject.ProjectUnionReporting.Models.TestData;

public class DbTestData
{
    public required int RepeatingDigitsNum { get; set; }
    public required int MaxRepeatingDigitsIdTestsNum { get; set; }
    public required int MockTestSecondsRunTime { get; set; }
    public required List<int> MockTestStatusIds { get; set; }
    public required StatusIds StatusIds { get; set; }
}