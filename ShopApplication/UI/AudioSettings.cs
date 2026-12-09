using System.Text.Json;
using ShopApplication.UI.Audio;

namespace ShopApplication.UI;

internal sealed class AudioSettings
{
    public string TrackId { get; set; } = MusicLibrary.Tracks[0].Id;
    public int MusicVolume { get; set; } = 40;
    public int EffectsVolume { get; set; } = 60;

    private static string SettingsPath =>
        Environment.GetEnvironmentVariable("SHOPAPPLICATION_AUDIO_SETTINGS") is { Length: > 0 } overridePath
            ? Path.GetFullPath(overridePath)
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ShopApplication", "audio-settings.json");

    public static AudioSettings Load()
    {
        try
        {
            string path = SettingsPath;
            if (File.Exists(path) &&
                JsonSerializer.Deserialize<AudioSettings>(File.ReadAllText(path)) is { } settings)
            {
                settings.TrackId = MusicLibrary.Find(settings.TrackId).Id;
                settings.MusicVolume = Math.Clamp(settings.MusicVolume, 0, 100);
                settings.EffectsVolume = Math.Clamp(settings.EffectsVolume, 0, 100);
                return settings;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
        {
            // The audio menu can still run with defaults when settings cannot be loaded.
        }

        return new AudioSettings();
    }

    public void Save()
    {
        try
        {
            string path = SettingsPath;
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(this));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Keep the selected values for this run when the settings file is unavailable.
        }
    }
}