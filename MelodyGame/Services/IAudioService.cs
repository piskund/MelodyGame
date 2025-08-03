using MelodyGame.Models;

namespace MelodyGame.Services;

/// <summary>
/// Интерфейс для аудио сервиса - современная практика DI
/// </summary>
public interface IAudioService : IDisposable
{
    event EventHandler<PlaybackStoppedEventArgs>? PlaybackStopped;
    event EventHandler<TimeSpan>? PositionChanged;
    
    Task<IReadOnlyList<MusicTrack>> LoadTracksFromFolderAsync(string folderPath);
    Task PlayTrackAsync(MusicTrack track);
    Task StopPlaybackAsync();
    Task<TimeSpan> GetCurrentPositionAsync();
    Task<bool> IsPlayingAsync();
}

public sealed record PlaybackStoppedEventArgs(StoppedEventArgs Args);