namespace YandexApiTestProject.Core.Models;

public class SessionSettings
{
    public required string HomeUrl { get; set; } 
    public required string RequestUrl { get; set; } 
    public required int WaitTrashInfoResponseSecondsTime { get; set; } 
}