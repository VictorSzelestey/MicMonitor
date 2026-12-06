namespace MicMonitorToggle;

internal sealed class AppSettings
{
    public string MicrophoneId { get; set; } = "";
    public string CueMode { get; set; } = "glass";
    public string CustomCuePath { get; set; } = "";
    public string Language { get; set; } = "en";
    private static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Mic Monitor", "settings.json");

    public static AppSettings Load()
    {
        try
        {
            var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new();
            if (string.IsNullOrWhiteSpace(settings.Language) || !new[] { "en", "hu", "ru", "uk", "pl", "cs" }.Contains(settings.Language, StringComparer.OrdinalIgnoreCase))
                settings.Language = "en";
            return settings;
        }
        catch { return new(); }
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }
}
