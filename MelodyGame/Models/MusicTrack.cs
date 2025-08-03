namespace MelodyGame.Models;

/// <summary>
/// Модель музыкального трека - используем record для immutable data
/// </summary>
public sealed record MusicTrack(
    string FilePath,
    string Name,
    TimeSpan Duration)
{
    public string DisplayName => Path.GetFileNameWithoutExtension(Name);
    
    public static MusicTrack FromFile(string filePath)
    {
        var fileName = Path.GetFileName(filePath);
        
        // Получаем длительность трека
        var duration = TimeSpan.Zero;
        try
        {
            using var audioFile = new AudioFileReader(filePath);
            duration = audioFile.TotalTime;
        }
        catch
        {
            // Если не удалось получить длительность, используем значение по умолчанию
        }
        
        return new MusicTrack(filePath, fileName, duration);
    }
}

/// <summary>
/// Состояние игры - тоже как record
/// </summary>
public sealed record GameState(
    bool IsPlaying,
    bool IsLoaded,
    MusicTrack? CurrentTrack,
    IReadOnlyList<MusicTrack> AvailableTracks,
    GameStatistics Statistics)
{
    public static GameState Initial => new(false, false, null, Array.Empty<MusicTrack>(), GameStatistics.Empty);
}