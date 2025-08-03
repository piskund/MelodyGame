namespace MelodyGame.Models;

/// <summary>
/// Статистика игры - отслеживание прогресса ученика
/// </summary>
public sealed record GameStatistics(
    int TotalAttempts,
    int CorrectAnswers,
    int IncorrectAnswers,
    int Score,
    TimeSpan TotalPlayTime)
{
    public static GameStatistics Empty => new(0, 0, 0, 0, TimeSpan.Zero);
    
    public double SuccessRate => TotalAttempts > 0 ? (double)CorrectAnswers / TotalAttempts * 100 : 0;
    
    public GameStatistics AddCorrectAnswer(int points = 10) => this with
    {
        TotalAttempts = TotalAttempts + 1,
        CorrectAnswers = CorrectAnswers + 1,
        Score = Score + points
    };
    
    public GameStatistics AddIncorrectAnswer(int penalty = 5) => this with
    {
        TotalAttempts = TotalAttempts + 1,
        IncorrectAnswers = IncorrectAnswers + 1,
        Score = Math.Max(0, Score - penalty)
    };
    
    public GameStatistics AddPlayTime(TimeSpan time) => this with
    {
        TotalPlayTime = TotalPlayTime.Add(time)
    };
}

/// <summary>
/// Результат ответа ученика
/// </summary>
public sealed record StudentAnswer(
    string GuessedName,
    string ActualName,
    bool IsCorrect,
    DateTime AnsweredAt)
{
    public static StudentAnswer Create(string guessedName, string actualName) => new(
        guessedName,
        actualName,
        IsAnswerCorrect(guessedName, actualName),
        DateTime.Now);
        
    private static bool IsAnswerCorrect(string guessed, string actual)
    {
        if (string.IsNullOrWhiteSpace(guessed) || string.IsNullOrWhiteSpace(actual))
            return false;
            
        // Нормализуем строки для сравнения
        var normalizedGuessed = NormalizeString(guessed);
        var normalizedActual = NormalizeString(actual);
        
        // Точное совпадение после нормализации
        if (normalizedGuessed == normalizedActual)
            return true;
            
        // Проверяем содержание одной строки в другой (для сокращений)
        if (normalizedActual.Contains(normalizedGuessed) || 
            normalizedGuessed.Contains(normalizedActual))
            return true;
            
        // Разбиваем на слова и проверяем пересечения
        var guessedWords = SplitAndNormalizeWords(normalizedGuessed);
        var actualWords = SplitAndNormalizeWords(normalizedActual);
        
        // Если хотя бы 70% слов совпадают, считаем правильным
        var matchingWords = guessedWords.Intersect(actualWords).Count();
        var totalWords = Math.Max(guessedWords.Length, actualWords.Length);
        
        if (totalWords > 0 && (double)matchingWords / totalWords >= 0.7)
            return true;
            
        // Проверяем схожесть с помощью расстояния Левенштейна
        var similarity = CalculateSimilarity(normalizedGuessed, normalizedActual);
        
        // Для коротких строк требуем большую схожесть
        var threshold = normalizedGuessed.Length <= 5 ? 0.8 : 0.65;
        
        return similarity >= threshold;
    }
    
    private static string NormalizeString(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;
            
        return input.ToLowerInvariant()
                   .Replace("ё", "е")           // ё -> е
                   .Replace("й", "и")           // й -> и  
                   .Replace("ъ", "")            // убираем ъ
                   .Replace("ь", "")            // убираем ь
                   .Replace("-", " ")           // дефис -> пробел
                   .Replace("_", " ")           // подчеркивание -> пробел
                   .Replace(".", "")            // убираем точки
                   .Replace(",", "")            // убираем запятые
                   .Replace("!", "")            // убираем восклицания
                   .Replace("?", "")            // убираем вопросы
                   .Replace("№", "")            // убираем номера
                   .Replace("#", "")            // убираем решетки
                   .Trim()
                   .Replace("  ", " ")          // двойные пробелы -> одинарные
                   .Replace("  ", " ");         // повторяем для тройных и более
    }
    
    private static string[] SplitAndNormalizeWords(string input)
    {
        return input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                   .Where(word => word.Length >= 2)  // игнорируем слишком короткие слова
                   .ToArray();
    }
             
    private static double CalculateSimilarity(string a, string b)
    {
        if (a == b) return 1.0;
        if (a.Length == 0 || b.Length == 0) return 0.0;
        
        // Используем алгоритм Левенштейна для вычисления схожести
        var editDistance = ComputeEditDistance(a, b);
        var maxLength = Math.Max(a.Length, b.Length);
        
        if (maxLength == 0) return 1.0;
        
        return 1.0 - (double)editDistance / maxLength;
    }
    
    private static int ComputeEditDistance(string a, string b)
    {
        if (a.Length == 0) return b.Length;
        if (b.Length == 0) return a.Length;
        
        var matrix = new int[a.Length + 1, b.Length + 1];
        
        // Инициализация первой строки и столбца
        for (var i = 0; i <= a.Length; i++)
            matrix[i, 0] = i;
        for (var j = 0; j <= b.Length; j++)
            matrix[0, j] = j;
            
        // Заполнение матрицы
        for (var i = 1; i <= a.Length; i++)
        {
            for (var j = 1; j <= b.Length; j++)
            {
                var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                
                matrix[i, j] = Math.Min(
                    Math.Min(
                        matrix[i - 1, j] + 1,      // удаление
                        matrix[i, j - 1] + 1),     // вставка
                    matrix[i - 1, j - 1] + cost); // замена
                    
                // Транспозиция (для лучшего распознавания опечаток)
                if (i > 1 && j > 1 && 
                    a[i - 1] == b[j - 2] && 
                    a[i - 2] == b[j - 1])
                {
                    matrix[i, j] = Math.Min(matrix[i, j], 
                        matrix[i - 2, j - 2] + cost);
                }
            }
        }
        
        return matrix[a.Length, b.Length];
    }
}