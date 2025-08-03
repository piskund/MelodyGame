namespace MelodyGame.Models;

/// <summary>
/// Пакет заданий для экспорта ученику
/// </summary>
public sealed record QuizPackage(
    string Id,
    string Title,
    string TeacherName,
    DateTime CreatedAt,
    IReadOnlyList<QuizTrack> Tracks)
{
    public static QuizPackage Create(string title, string teacherName, IEnumerable<MusicTrack> tracks) => new(
        Guid.NewGuid().ToString("N")[..8], // короткий ID
        title,
        teacherName,
        DateTime.Now,
        tracks.Select(QuizTrack.FromMusicTrack).ToList().AsReadOnly());
}

/// <summary>
/// Трек в квизе с аудио данными
/// </summary>
public sealed record QuizTrack(
    string Id,
    string CorrectAnswer,
    string AudioDataBase64,
    string AudioFormat,
    TimeSpan Duration)
{
    public static QuizTrack FromMusicTrack(MusicTrack track)
    {
        try
        {
            // Читаем аудио файл и конвертируем в Base64
            var audioBytes = File.ReadAllBytes(track.FilePath);
            var base64Audio = Convert.ToBase64String(audioBytes);
            var format = Path.GetExtension(track.FilePath).ToLowerInvariant();
            
            return new QuizTrack(
                Guid.NewGuid().ToString("N")[..6],
                track.DisplayName,
                base64Audio,
                format,
                track.Duration);
        }
        catch
        {
            throw new InvalidOperationException($"Cannot read audio file: {track.FilePath}");
        }
    }
}

/// <summary>
/// Результат прохождения квиза учеником
/// </summary>
public sealed record QuizResult(
    string QuizId,
    string StudentName,
    DateTime CompletedAt,
    IReadOnlyList<StudentQuizAnswer> Answers,
    int TotalScore,
    double SuccessRate)
{
    public static QuizResult Create(string quizId, string studentName, IEnumerable<StudentQuizAnswer> answers)
    {
        var answersList = answers.ToList().AsReadOnly();
        var correctCount = answersList.Count(a => a.IsCorrect);
        var totalCount = answersList.Count;
        var successRate = totalCount > 0 ? (double)correctCount / totalCount * 100 : 0;
        var score = answersList.Sum(a => a.IsCorrect ? 10 : 0);
        
        return new QuizResult(
            quizId,
            studentName,
            DateTime.Now,
            answersList,
            score,
            successRate);
    }
}

/// <summary>
/// Ответ ученика на один трек
/// </summary>
public sealed record StudentQuizAnswer(
    string TrackId,
    string StudentAnswer,
    string CorrectAnswer,
    bool IsCorrect,
    TimeSpan ListenTime);