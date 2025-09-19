namespace Userinterface.Core.Models;

public class SessionSettings
{
    public required string HomeUrl { get; set; } 
    public bool CloseDriverAfterWork { get; set; } 
    public int WaitHelpFormHideSecondsTime { get; set; } 
    public int CheckHelpFormPositionsMilliSecondsDelay { get; set; } 
    public int WaitOpenFileDialogMilliSecondsTime { get; set; } 
}