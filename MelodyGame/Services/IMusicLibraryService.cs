using MelodyGame.Models;

namespace MelodyGame.Services;

/// <summary>
/// Интерфейс для управления музыкальной библиотекой
/// </summary>
public interface IMusicLibraryService
{
    Task<IReadOnlyList<MusicTrack>> AddTracksFromFolderAsync(string folderPath);
    Task<IReadOnlyList<MusicTrack>> AddTracksFromFilesAsync(string[] filePaths);
    Task<bool> RemoveTrackAsync(MusicTrack track);
    Task<bool> SaveLibraryAsync(string filePath, string libraryName);
    Task<IReadOnlyList<MusicTrack>> LoadLibraryAsync(string filePath);
    Task<string[]> SelectMusicFilesAsync();
    IReadOnlyList<MusicTrack> CurrentTracks { get; }
}