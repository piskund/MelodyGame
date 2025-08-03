namespace MelodyGame.Configuration;

/// <summary>
/// Конфигурация приложения - modern C# record
/// </summary>
public sealed record AppSettings
{
    public string DefaultMusicFolder { get; init; } = string.Empty;
    public string[] SupportedFormats { get; init; } = Array.Empty<string>();
    public int ProgressUpdateInterval { get; init; } = 100;
    public bool AutoShowTrackList { get; init; } = true;
}