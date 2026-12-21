namespace Helpdesk.Application.Settings;

public class AttachmentSettings
{
    public string StoragePath { get; set; } = "App_Data/Attachments";

    public int MaxFileSizeInMB { get; set; } = 5;
}