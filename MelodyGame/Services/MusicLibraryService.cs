using MelodyGame.Models;
using System.Text.Json;

namespace MelodyGame.Services;

/// <summary>
/// Современная реализация сервиса управления музыкальной библиотекой
/// </summary>
public sealed class MusicLibraryService : IMusicLibraryService
{
    private readonly ILogger<MusicLibraryService> _logger;
    private readonly List<MusicTrack> _currentTracks = new();
    private readonly string[] _supportedExtensions = { "*.mp3", "*.wav", "*.m4a", "*.flac", "*.wma" };

    public IReadOnlyList<MusicTrack> CurrentTracks => _currentTracks.AsReadOnly();

    public MusicLibraryService(ILogger<MusicLibraryService> logger)
    {
        _logger = logger;
    }

    public async Task<IReadOnlyList<MusicTrack>> AddTracksFromFolderAsync(string folderPath)
    {
        _logger.LogInformation("Loading tracks from folder: {FolderPath}", folderPath);
        
        try
        {
            var tracks = new List<MusicTrack>();
            
            await Task.Run(() =>
            {
                foreach (var extension in _supportedExtensions)
                {
                    var files = Directory.GetFiles(folderPath, extension, SearchOption.AllDirectories);
                    tracks.AddRange(files.Select(MusicTrack.FromFile));
                }
            });
            
            // Заменяем всю коллекцию при загрузке папки
            _currentTracks.Clear();
            _currentTracks.AddRange(tracks);
            
            _logger.LogInformation("Loaded {Count} tracks from folder", tracks.Count);
            return CurrentTracks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading tracks from folder: {FolderPath}", folderPath);
            throw;
        }
    }

    public async Task<IReadOnlyList<MusicTrack>> AddTracksFromFilesAsync(string[] filePaths)
    {
        _logger.LogInformation("Adding {Count} files to library", filePaths.Length);
        
        try
        {
            var newTracks = new List<MusicTrack>();
            
            await Task.Run(() =>
            {
                foreach (var filePath in filePaths)
                {
                    if (File.Exists(filePath) && IsSupportedFormat(filePath))
                    {
                        try
                        {
                            var track = MusicTrack.FromFile(filePath);
                            
                            // Проверяем, нет ли уже такого трека
                            if (!_currentTracks.Any(t => t.FilePath == track.FilePath))
                            {
                                newTracks.Add(track);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Could not load track from {FilePath}", filePath);
                        }
                    }
                }
            });
            
            _currentTracks.AddRange(newTracks);
            
            _logger.LogInformation("Added {Count} new tracks to library", newTracks.Count);
            return CurrentTracks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding tracks from files");
            throw;
        }
    }

    public async Task<bool> RemoveTrackAsync(MusicTrack track)
    {
        _logger.LogInformation("Removing track: {TrackName}", track.DisplayName);
        
        try
        {
            await Task.Run(() =>
            {
                var trackToRemove = _currentTracks.FirstOrDefault(t => t.FilePath == track.FilePath);
                if (trackToRemove != null)
                {
                    _currentTracks.Remove(trackToRemove);
                }
            });
            
            _logger.LogInformation("Successfully removed track: {TrackName}", track.DisplayName);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing track: {TrackName}", track.DisplayName);
            return false;
        }
    }

    public async Task<bool> SaveLibraryAsync(string filePath, string libraryName)
    {
        _logger.LogInformation("Saving library '{LibraryName}' to {FilePath}", libraryName, filePath);
        
        try
        {
            var library = MusicLibrary.Create(
                libraryName, 
                _currentTracks.Select(t => t.FilePath));
            
            var json = JsonSerializer.Serialize(library, new JsonSerializerOptions 
            { 
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            
            await File.WriteAllTextAsync(filePath, json);
            
            _logger.LogInformation("Successfully saved library with {Count} tracks", _currentTracks.Count);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving library to {FilePath}", filePath);
            return false;
        }
    }

    public async Task<IReadOnlyList<MusicTrack>> LoadLibraryAsync(string filePath)
    {
        _logger.LogInformation("Loading library from {FilePath}", filePath);
        
        try
        {
            var json = await File.ReadAllTextAsync(filePath);
            var library = JsonSerializer.Deserialize<MusicLibrary>(json);
            
            if (library == null)
            {
                throw new InvalidOperationException("Could not deserialize library");
            }
            
            var tracks = await library.ToTracksAsync();
            
            _currentTracks.Clear();
            _currentTracks.AddRange(tracks);
            
            _logger.LogInformation("Successfully loaded library '{LibraryName}' with {Count} tracks", 
                library.Name, tracks.Count);
            
            return CurrentTracks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading library from {FilePath}", filePath);
            throw;
        }
    }

    public async Task<string[]> SelectMusicFilesAsync()
    {
        return await Task.FromResult(Array.Empty<string>());
    }

    private bool IsSupportedFormat(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        var supportedExtensions = new[] { ".mp3", ".wav", ".m4a", ".flac", ".wma" };
        return supportedExtensions.Contains(extension);
    }
}