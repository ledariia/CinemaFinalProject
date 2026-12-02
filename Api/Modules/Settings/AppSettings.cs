namespace WebApplication1.Modules.Settings;

public class AppSettings
{
    public const string SectionName = "AppSettings";
    public string ApplicationName { get; set; } = "CinemaApi";
    public string StoragePath { get; set; } = "uploads";
}