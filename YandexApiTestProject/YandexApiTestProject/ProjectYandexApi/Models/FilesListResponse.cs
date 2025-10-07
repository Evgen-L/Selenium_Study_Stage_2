namespace YandexApiTestProject.ProjectYandexApi.Models;

public class FilesListResponse
{
    public List<FileItem> Items { get; set; }
    public int Limit { get; set; }
    public int Offset { get; set; }
}