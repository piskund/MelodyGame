using MelodyGame.Models;

namespace MelodyGame.Services;

/// <summary>
/// Современная реализация аудио сервиса с async/await
/// </summary>
public sealed class AudioService : IAudioService
{
    private readonly ILogger<AudioService> _logger;
    private WaveOutEvent? _waveOut;
    private AudioFileReader? _audioFileReader;
    private readonly System.Windows.Forms.Timer _positionTimer;
    
    public event EventHandler<PlaybackStoppedEventArgs>? PlaybackStopped;
    public event EventHandler<TimeSpan>? PositionChanged;

    public AudioService(ILogger<AudioService> logger)
    {
        _logger = logger;
        
        // Создаем таймер для отслеживания позиции
        _positionTimer = new System.Windows.Forms.Timer
        {
            Interval = 100 // 100мс
        };
        _positionTimer.Tick += OnPositionTimerTick;
    }

    public async Task<IReadOnlyList<MusicTrack>> LoadTracksFromFolderAsync(string folderPath)
    {
        _logger.LogInformation("Loading tracks from folder: {FolderPath}", folderPath);
        
        try
        {
            var supportedExtensions = new[] { "*.mp3", "*.wav", "*.m4a", "*.flac" };
            var tracks = new List<MusicTrack>();
            
            // Асинхронное чтение файлов
            await Task.Run(() =>
            {
                foreach (var extension in supportedExtensions)
                {
                    var files = Directory.GetFiles(folderPath, extension, SearchOption.AllDirectories);
                    tracks.AddRange(files.Select(MusicTrack.FromFile));
                }
            });
            
            _logger.LogInformation("Loaded {Count} tracks", tracks.Count);
            return tracks.AsReadOnly();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading tracks from folder: {FolderPath}", folderPath);
            throw;
        }
    }

    public async Task PlayTrackAsync(MusicTrack track)
    {
        _logger.LogInformation("Playing track: {TrackName}", track.DisplayName);
        
        try
        {
            await StopPlaybackAsync();
            
            // Создаем новые объекты для воспроизведения
            _audioFileReader = new AudioFileReader(track.FilePath);
            _waveOut = new WaveOutEvent();
            
            _waveOut.Init(_audioFileReader);
            _waveOut.PlaybackStopped += OnPlaybackStopped;
            
            _waveOut.Play();
            _positionTimer.Start();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error playing track: {TrackName}", track.DisplayName);
            throw;
        }
    }

    public Task StopPlaybackAsync()
    {
        _logger.LogDebug("Stopping playback");
        
        return Task.Run(() =>
        {
            _positionTimer.Stop();
            
            if (_waveOut is not null)
            {
                _waveOut.PlaybackStopped -= OnPlaybackStopped;
                _waveOut.Stop();
                _waveOut.Dispose();
                _waveOut = null;
            }
            
            _audioFileReader?.Dispose();
            _audioFileReader = null;
        });
    }

    public Task<TimeSpan> GetCurrentPositionAsync()
    {
        return Task.FromResult(_audioFileReader?.CurrentTime ?? TimeSpan.Zero);
    }

    public Task<bool> IsPlayingAsync()
    {
        return Task.FromResult(_waveOut?.PlaybackState == PlaybackState.Playing);
    }

    private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        _positionTimer.Stop();
        PlaybackStopped?.Invoke(this, new PlaybackStoppedEventArgs(e));
    }

    private async void OnPositionTimerTick(object? sender, EventArgs e)
    {
        var position = await GetCurrentPositionAsync();
        PositionChanged?.Invoke(this, position);
    }

    public void Dispose()
    {
        _positionTimer.Dispose();
        _waveOut?.Dispose();
        _audioFileReader?.Dispose();
    }
}