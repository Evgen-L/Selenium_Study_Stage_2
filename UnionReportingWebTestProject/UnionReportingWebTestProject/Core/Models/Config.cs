namespace UnionReportingWebTestProject.Core.Models;

public class Config
{
    public required SessionSettings SessionSettings { get; set; }
    public required TestDataPath TestDataPath { get; set; }
}