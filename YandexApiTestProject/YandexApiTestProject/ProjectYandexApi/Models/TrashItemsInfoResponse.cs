using System.Text.Json.Serialization;

namespace YandexApiTestProject.ProjectYandexApi.Models;

public class TrashItemsInfoResponse
{
    [JsonPropertyName("_embedded")]
    public FilesListResponse FilesListResponse { get; set; }
}