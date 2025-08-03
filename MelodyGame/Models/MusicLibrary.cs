namespace MelodyGame.Models;

/// <summary>
/// Модель музыкальной библиотеки для сериализации
/// </summary>
public sealed record MusicLibrary(
    string Name,
    DateTime CreatedAt,
    DateTime LastUpdated,
    IReadOnlyList<string> TrackPaths)
{
    public static MusicLibrary Create(string name, IEnumerable<string> trackPaths) => new(
        name,
        DateTime.Now,
        DateTime.Now,
        trackPaths.ToList().AsReadOnly());
        
    public MusicLibrary AddTracks(IEnumerable<string> newTracks) => this with
    {
        LastUpdated = DateTime.Now,
        TrackPaths = TrackPaths.Concat(newTracks).Distinct().ToList().AsReadOnly()
    };
    
    public MusicLibrary RemoveTrack(string trackPath) => this with
    {
        LastUpdated = DateTime.Now,
        TrackPaths = TrackPaths.Where(path => path != trackPath).ToList().AsReadOnly()
    };
    
    public async Task<IReadOnlyList<MusicTrack>> ToTracksAsync()
    {
        var validTracks = new List<MusicTrack>();
        
        await Task.Run(() =>
        {
            foreach (var path in TrackPaths)
            {
                if (File.Exists(path))
                {
                    try
                    {
                        validTracks.Add(MusicTrack.FromFile(path));
                    }
                    catch
                    {
                        // Пропускаем поврежденные файлы
                    }
                }
            }
        });
        
        return validTracks.AsReadOnly();
    }
}