using MelodyGame.Models;

namespace MelodyGame.Presenters;

/// <summary>
/// Интерфейс представления (View) в MVP паттерне
/// </summary>
public interface IMelodyGameView
{
    event EventHandler? PlayRequested;
    event EventHandler? StopRequested;
    event EventHandler? LoadMusicRequested;
    event EventHandler? ResetStatsRequested;
    event EventHandler? AddFilesRequested;
    event EventHandler? RemoveTrackRequested;
    event EventHandler? SaveLibraryRequested;
    event EventHandler? LoadLibraryRequested;
    event EventHandler? CreateQuizRequested;
    
    void UpdateGameState(GameState gameState);
    void ShowTrackName(string trackName);
    void ShowLoadingIndicator(bool isLoading);
    void ShowError(string message);
    void UpdateProgress(TimeSpan current, TimeSpan total);
    void ShowAnswerResult(StudentAnswer answer);
    void UpdateStatistics(GameStatistics statistics);
    Task<string?> SelectMusicFolderAsync();
    Task<string?> GetStudentAnswerAsync();
    Task<string[]> SelectMusicFilesAsync();
    Task<string?> SelectSaveLibraryFileAsync();
    Task<string?> SelectLoadLibraryFileAsync();
    string? GetSelectedTrackPath();
    Task<(string title, string teacherName, string filePath)?> GetQuizDetailsAsync();
}