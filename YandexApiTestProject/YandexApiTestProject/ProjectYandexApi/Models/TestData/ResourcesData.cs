namespace YandexApiTestProject.ProjectYandexApi.Models.TestData;

public class ResourcesData
{
    public required string TestImagePath { get; set; }
    public required string TestTxtUploadPath { get; set; }
    public required string TestTxtFileName { get; set; }
    public required int TextLength { get; set; }
    public bool? OverwriteTestTxt { get; set; }
}