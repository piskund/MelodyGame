using MelodyGame.Models;
using MelodyGame.Services;

namespace MelodyGame.Presenters;

/// <summary>
/// Presenter в MVP паттерне - содержит всю бизнес-логику
/// </summary>
public sealed class MelodyGamePresenter : IDisposable
{
    private readonly IMelodyGameView _view;
    private readonly IAudioService _audioService;
    private readonly IMusicLibraryService _libraryService;
    private readonly ILogger<MelodyGamePresenter> _logger;
    private readonly Random _random = new();
    
    private GameState _currentState = GameState.Initial;
    private DateTime _playStartTime;

    public MelodyGamePresenter(
        IMelodyGameView view, 
        IAudioService audioService,
        IMusicLibraryService libraryService,
        ILogger<MelodyGamePresenter> logger)
    {
        _view = view;
        _audioService = audioService;
        _libraryService = libraryService;
        _logger = logger;
        
        SubscribeToViewEvents();
        SubscribeToAudioEvents();
    }

    private void SubscribeToViewEvents()
    {
        _view.PlayRequested += OnPlayRequested;
        _view.StopRequested += OnStopRequested;
        _view.LoadMusicRequested += OnLoadMusicRequested;
        _view.ResetStatsRequested += OnResetStatsRequested;
        _view.AddFilesRequested += OnAddFilesRequested;
        _view.RemoveTrackRequested += OnRemoveTrackRequested;
        _view.SaveLibraryRequested += OnSaveLibraryRequested;
        _view.LoadLibraryRequested += OnLoadLibraryRequested;
        _view.CreateQuizRequested += OnCreateQuizRequested;
    }

    private void SubscribeToAudioEvents()
    {
        _audioService.PlaybackStopped += OnPlaybackStopped;
        _audioService.PositionChanged += OnPositionChanged;
    }

    private async void OnPlayRequested(object? sender, EventArgs e)
    {
        try
        {
            if (_currentState.AvailableTracks.Count == 0)
            {
                _view.ShowError("Сначала загрузите музыкальные файлы!");
                return;
            }

            // Выбираем случайный трек
            var randomIndex = _random.Next(_currentState.AvailableTracks.Count);
            var selectedTrack = _currentState.AvailableTracks[randomIndex];
            
            _logger.LogInformation("Starting playback of track: {TrackName}", selectedTrack.DisplayName);
            
            _playStartTime = DateTime.Now;
            await _audioService.PlayTrackAsync(selectedTrack);
            
            // Обновляем состояние
            _currentState = _currentState with 
            { 
                IsPlaying = true, 
                CurrentTrack = selectedTrack 
            };
            
            _view.UpdateGameState(_currentState);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during playback");
            _view.ShowError($"Ошибка воспроизведения: {ex.Message}");
        }
    }

    private async void OnStopRequested(object? sender, EventArgs e)
    {
        try
        {
            await _audioService.StopPlaybackAsync();
            
            if (_currentState.CurrentTrack is not null)
            {
                // Вычисляем время прослушивания
                var listenTime = DateTime.Now - _playStartTime;
                _currentState = _currentState with 
                { 
                    Statistics = _currentState.Statistics.AddPlayTime(listenTime)
                };
                
                // Получаем ответ ученика
                var studentGuess = await _view.GetStudentAnswerAsync();
                
                if (!string.IsNullOrEmpty(studentGuess))
                {
                    // Создаем объект ответа и проверяем правильность
                    var answer = StudentAnswer.Create(studentGuess, _currentState.CurrentTrack.DisplayName);
                    
                    // Обновляем статистику
                    _currentState = _currentState with 
                    { 
                        Statistics = answer.IsCorrect 
                            ? _currentState.Statistics.AddCorrectAnswer()
                            : _currentState.Statistics.AddIncorrectAnswer()
                    };
                    
                    // Показываем результат
                    _view.ShowAnswerResult(answer);
                }
                
                // Показываем правильное название
                _view.ShowTrackName(_currentState.CurrentTrack.DisplayName);
                
                // Обновляем статистику в интерфейсе
                _view.UpdateStatistics(_currentState.Statistics);
            }
            
            // Обновляем состояние
            _currentState = _currentState with { IsPlaying = false };
            _view.UpdateGameState(_currentState);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error stopping playback");
            _view.ShowError($"Ошибка остановки: {ex.Message}");
        }
    }

    private async void OnLoadMusicRequested(object? sender, EventArgs e)
    {
        try
        {
            var folderPath = await _view.SelectMusicFolderAsync();
            if (string.IsNullOrEmpty(folderPath))
                return;

            _view.ShowLoadingIndicator(true);
            
            var tracks = await _libraryService.AddTracksFromFolderAsync(folderPath);
            
            _currentState = _currentState with 
            { 
                IsLoaded = tracks.Count > 0,
                AvailableTracks = tracks
            };
            
            _view.UpdateGameState(_currentState);
            
            if (tracks.Count == 0)
            {
                _view.ShowError("В выбранной папке не найдено поддерживаемых музыкальных файлов");
            }
            else
            {
                _logger.LogInformation("Successfully loaded {Count} tracks", tracks.Count);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading music");
            _view.ShowError($"Ошибка загрузки музыки: {ex.Message}");
        }
        finally
        {
            _view.ShowLoadingIndicator(false);
        }
    }

    private async void OnPlaybackStopped(object? sender, PlaybackStoppedEventArgs e)
    {
        // Если воспроизведение завершилось естественным образом (трек закончился)
        if (_currentState.CurrentTrack is not null)
        {
            // Автоматически вызываем логику остановки
            await Task.Run(() => OnStopRequested(this, EventArgs.Empty));
        }
    }

    private void OnResetStatsRequested(object? sender, EventArgs e)
    {
        _logger.LogInformation("Resetting game statistics");
        
        _currentState = _currentState with { Statistics = GameStatistics.Empty };
        _view.UpdateStatistics(_currentState.Statistics);
        _view.UpdateGameState(_currentState);
    }

    private async void OnAddFilesRequested(object? sender, EventArgs e)
    {
        try
        {
            var filePaths = await _view.SelectMusicFilesAsync();
            if (filePaths.Length == 0)
                return;

            _view.ShowLoadingIndicator(true);
            
            var tracks = await _libraryService.AddTracksFromFilesAsync(filePaths);
            
            _currentState = _currentState with 
            { 
                IsLoaded = tracks.Count > 0,
                AvailableTracks = tracks
            };
            
            _view.UpdateGameState(_currentState);
            
            _logger.LogInformation("Added {Count} files to library", filePaths.Length);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding files to library");
            _view.ShowError($"Ошибка добавления файлов: {ex.Message}");
        }
        finally
        {
            _view.ShowLoadingIndicator(false);
        }
    }

    private async void OnRemoveTrackRequested(object? sender, EventArgs e)
    {
        try
        {
            var selectedTrackPath = _view.GetSelectedTrackPath();
            if (string.IsNullOrEmpty(selectedTrackPath))
            {
                _view.ShowError("Выберите трек для удаления из списка");
                return;
            }

            var trackToRemove = _currentState.AvailableTracks
                .FirstOrDefault(t => t.FilePath == selectedTrackPath);
                
            if (trackToRemove == null)
            {
                _view.ShowError("Трек не найден в библиотеке");
                return;
            }

            var result = MessageBox.Show(
                $"Удалить трек \"{trackToRemove.DisplayName}\" из библиотеки?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                await _libraryService.RemoveTrackAsync(trackToRemove);
                
                _currentState = _currentState with 
                { 
                    AvailableTracks = _libraryService.CurrentTracks,
                    IsLoaded = _libraryService.CurrentTracks.Count > 0
                };
                
                _view.UpdateGameState(_currentState);
                
                _logger.LogInformation("Removed track: {TrackName}", trackToRemove.DisplayName);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing track");
            _view.ShowError($"Ошибка удаления трека: {ex.Message}");
        }
    }

    private async void OnSaveLibraryRequested(object? sender, EventArgs e)
    {
        try
        {
            if (_currentState.AvailableTracks.Count == 0)
            {
                _view.ShowError("Нет треков для сохранения");
                return;
            }

            var filePath = await _view.SelectSaveLibraryFileAsync();
            if (string.IsNullOrEmpty(filePath))
                return;

            var libraryName = Path.GetFileNameWithoutExtension(filePath);
            
            _view.ShowLoadingIndicator(true);
            
            var success = await _libraryService.SaveLibraryAsync(filePath, libraryName);
            
            if (success)
            {
                MessageBox.Show(
                    $"Библиотека \"{libraryName}\" успешно сохранена!\nТреков: {_currentState.AvailableTracks.Count}",
                    "Сохранение завершено",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                    
                _logger.LogInformation("Saved library with {Count} tracks", _currentState.AvailableTracks.Count);
            }
            else
            {
                _view.ShowError("Не удалось сохранить библиотеку");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving library");
            _view.ShowError($"Ошибка сохранения библиотеки: {ex.Message}");
        }
        finally
        {
            _view.ShowLoadingIndicator(false);
        }
    }

    private async void OnLoadLibraryRequested(object? sender, EventArgs e)
    {
        try
        {
            var filePath = await _view.SelectLoadLibraryFileAsync();
            if (string.IsNullOrEmpty(filePath))
                return;

            _view.ShowLoadingIndicator(true);
            
            var tracks = await _libraryService.LoadLibraryAsync(filePath);
            
            _currentState = _currentState with 
            { 
                IsLoaded = tracks.Count > 0,
                AvailableTracks = tracks
            };
            
            _view.UpdateGameState(_currentState);
            
            var libraryName = Path.GetFileNameWithoutExtension(filePath);
            MessageBox.Show(
                $"Библиотека \"{libraryName}\" успешно загружена!\nТреков: {tracks.Count}",
                "Загрузка завершена",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                
            _logger.LogInformation("Loaded library with {Count} tracks", tracks.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading library");
            _view.ShowError($"Ошибка загрузки библиотеки: {ex.Message}");
        }
        finally
        {
            _view.ShowLoadingIndicator(false);
        }
    }

    private async void OnCreateQuizRequested(object? sender, EventArgs e)
    {
        try
        {
            if (_currentState.AvailableTracks.Count == 0)
            {
                _view.ShowError("Сначала загрузите треки для создания квиза");
                return;
            }

            var quizDetails = await _view.GetQuizDetailsAsync();
            if (quizDetails == null)
                return;

            var (title, teacherName, filePath) = quizDetails.Value;

            _view.ShowLoadingIndicator(true);

            // Создаем квиз пакет
            var quizPackage = QuizPackage.Create(title, teacherName, _currentState.AvailableTracks);

            // Сериализуем в JSON
            var json = System.Text.Json.JsonSerializer.Serialize(quizPackage, new System.Text.Json.JsonSerializerOptions 
            { 
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            // Сохраняем файл квиза
            await File.WriteAllTextAsync(filePath, json);

            // Создаем HTML-страницу для ученика
            var htmlPath = Path.ChangeExtension(filePath, ".html");
            await CreateStudentHtmlPage(quizPackage, htmlPath);

            MessageBox.Show(
                $"Квиз создан!\n\n" +
                $"📋 Название: {title}\n" +
                $"🎵 Треков: {_currentState.AvailableTracks.Count}\n" +
                $"💾 Файл данных: {Path.GetFileName(filePath)}\n" +
                $"🌐 HTML для ученика: {Path.GetFileName(htmlPath)}\n\n" +
                $"Отправьте HTML-файл ученику!",
                "Квиз готов!",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _logger.LogInformation("Created quiz '{Title}' with {Count} tracks", title, _currentState.AvailableTracks.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating quiz");
            _view.ShowError($"Ошибка создания квиза: {ex.Message}");
        }
        finally
        {
            _view.ShowLoadingIndicator(false);
        }
    }

    private async Task CreateStudentHtmlPage(QuizPackage quiz, string htmlPath)
    {
        var html = $$$"""
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Квиз: {{{quiz.Title}}}</title>
    <style>
        body {{ font-family: Arial, sans-serif; max-width: 800px; margin: 0 auto; padding: 20px; background: #f5f5f5; }}
        .container {{ background: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; margin-bottom: 30px; }}
        .quiz-info {{ background: #e3f2fd; padding: 15px; border-radius: 5px; margin-bottom: 20px; }}
        .track-container {{ background: #f9f9f9; padding: 20px; border-radius: 5px; margin: 20px 0; }}
        .controls {{ text-align: center; margin: 20px 0; }}
        button {{ padding: 10px 20px; font-size: 16px; border: none; border-radius: 5px; cursor: pointer; margin: 5px; }}
        .play-btn {{ background: #4CAF50; color: white; }}
        .stop-btn {{ background: #f44336; color: white; }}
        .submit-btn {{ background: #2196F3; color: white; }}
        input[type="text"] {{ width: 100%; padding: 10px; font-size: 16px; border: 1px solid #ddd; border-radius: 5px; }}
        .result {{ padding: 15px; margin: 10px 0; border-radius: 5px; }}
        .correct {{ background: #d4edda; color: #155724; border: 1px solid #c3e6cb; }}
        .incorrect {{ background: #f8d7da; color: #721c24; border: 1px solid #f5c6cb; }}
        .progress {{ background: #e0e0e0; height: 20px; border-radius: 10px; margin: 10px 0; }}
        .progress-bar {{ background: #2196F3; height: 100%; border-radius: 10px; transition: width 0.3s; }}
        .stats {{ display: flex; justify-content: space-around; margin: 20px 0; }}
        .stat {{ text-align: center; }}
    </style>
</head>
<body>
    <div class="container">
        <div class="header">
            <h1>🎵 {{{quiz.Title}}}</h1>
            <p>Учитель: {{{quiz.TeacherName}}}</p>
        </div>
        
        <div class="quiz-info">
            <p><strong>📅 Дата создания:</strong> {{{quiz.CreatedAt:dd.MM.yyyy HH:mm}}}</p>
            <p><strong>🎯 Всего треков:</strong> {{{quiz.Tracks.Count}}}</p>
            <p><strong>📝 Инструкция:</strong> Слушайте мелодию и вводите её название</p>
        </div>

        <div id="studentName" style="margin-bottom: 20px;">
            <label for="nameInput"><strong>Ваше имя:</strong></label>
            <input type="text" id="nameInput" placeholder="Введите ваше имя" style="margin-top: 5px;">
            <button onclick="startQuiz()" class="submit-btn">Начать квиз</button>
        </div>

        <div id="quizArea" style="display: none;">
            <div class="progress">
                <div class="progress-bar" id="progressBar" style="width: 0%"></div>
            </div>
            
            <div class="track-container">
                <h3 id="trackTitle">Трек 1</h3>
                <div class="controls">
                    <button onclick="playTrack()" class="play-btn" id="playBtn">▶ Играть</button>
                    <button onclick="stopTrack()" class="stop-btn" id="stopBtn" disabled>⏹ Стоп</button>
                </div>
                <audio id="audioPlayer" style="display: none;"></audio>
                
                <div id="answerSection" style="display: none; margin-top: 20px;">
                    <label for="answerInput"><strong>Название трека:</strong></label>
                    <input type="text" id="answerInput" placeholder="Введите название мелодии">
                    <button onclick="submitAnswer()" class="submit-btn">Ответить</button>
                    <button onclick="skipTrack()" style="background: #9e9e9e; color: white;">Пропустить</button>
                </div>
                
                <div id="result"></div>
            </div>

            <div class="stats">
                <div class="stat">
                    <h3 id="score">0</h3>
                    <p>Очки</p>
                </div>
                <div class="stat">
                    <h3 id="correct">0</h3>
                    <p>Правильно</p>
                </div>
                <div class="stat">
                    <h3 id="total">0</h3>
                    <p>Всего</p>
                </div>
            </div>
        </div>

        <div id="finalResults" style="display: none; text-align: center;">
            <h2>🎉 Квиз завершен!</h2>
            <div id="finalStats"></div>
            <button onclick="downloadResults()" class="submit-btn">📥 Скачать результаты</button>
        </div>
    </div>

    <script>
        const quizData = {{{System.Text.Json.JsonSerializer.Serialize(quiz, new System.Text.Json.JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping })}}};
        let currentTrackIndex = 0;
        let studentName = '';
        let answers = [];
        let startTime;

        function startQuiz() {{
            studentName = document.getElementById('nameInput').value.trim();
            if (!studentName) {{
                alert('Пожалуйста, введите ваше имя');
                return;
            }}
            document.getElementById('studentName').style.display = 'none';
            document.getElementById('quizArea').style.display = 'block';
            loadTrack();
        }}

        function loadTrack() {{
            if (currentTrackIndex >= quizData.tracks.length) {{
                showFinalResults();
                return;
            }}

            const track = quizData.tracks[currentTrackIndex];
            document.getElementById('trackTitle').textContent = `Трек ${{currentTrackIndex + 1}} из ${{quizData.tracks.length}}`;
            
            const audio = document.getElementById('audioPlayer');
            audio.src = `data:audio/${{track.audioFormat.substring(1)}};base64,${{track.audioDataBase64}}`;
            
            document.getElementById('answerSection').style.display = 'none';
            document.getElementById('result').innerHTML = '';
            document.getElementById('answerInput').value = '';
            document.getElementById('playBtn').disabled = false;
            document.getElementById('stopBtn').disabled = true;

            updateProgress();
        }}

        function playTrack() {{
            startTime = Date.now();
            const audio = document.getElementById('audioPlayer');
            audio.play();
            document.getElementById('playBtn').disabled = true;
            document.getElementById('stopBtn').disabled = false;
        }}

        function stopTrack() {{
            const audio = document.getElementById('audioPlayer');
            audio.pause();
            audio.currentTime = 0;
            document.getElementById('playBtn').disabled = false;
            document.getElementById('stopBtn').disabled = true;
            document.getElementById('answerSection').style.display = 'block';
            document.getElementById('answerInput').focus();
        }}

        function submitAnswer() {{
            const answer = document.getElementById('answerInput').value.trim();
            if (!answer) {{
                alert('Пожалуйста, введите ответ');
                return;
            }}
            
            const track = quizData.tracks[currentTrackIndex];
            const isCorrect = checkAnswer(answer, track.correctAnswer);
            const listenTime = Date.now() - startTime;
            
            answers.push({{
                trackId: track.id,
                studentAnswer: answer,
                correctAnswer: track.correctAnswer,
                isCorrect: isCorrect,
                listenTime: listenTime
            }});

            showResult(isCorrect, track.correctAnswer);
            updateStats();
            
            setTimeout(() => {{
                currentTrackIndex++;
                loadTrack();
            }}, 3000);
        }}

        function skipTrack() {{
            const track = quizData.tracks[currentTrackIndex];
            answers.push({{
                trackId: track.id,
                studentAnswer: '',
                correctAnswer: track.correctAnswer,
                isCorrect: false,
                listenTime: 0
            }});

            showResult(false, track.correctAnswer);
            updateStats();
            
            setTimeout(() => {{
                currentTrackIndex++;
                loadTrack();
            }}, 2000);
        }}

        function checkAnswer(student, correct) {{
            const normalize = (str) => str.toLowerCase().replace(/[^а-яё\s]/g, '').trim();
            const studentNorm = normalize(student);
            const correctNorm = normalize(correct);
            
            if (studentNorm === correctNorm) return true;
            if (correctNorm.includes(studentNorm) || studentNorm.includes(correctNorm)) return true;
            
            return similarity(studentNorm, correctNorm) > 0.7;
        }}

        function similarity(a, b) {{
            const matrix = [];
            for (let i = 0; i <= b.length; i++) {{
                matrix[i] = [i];
            }}
            for (let j = 0; j <= a.length; j++) {{
                matrix[0][j] = j;
            }}
            for (let i = 1; i <= b.length; i++) {{
                for (let j = 1; j <= a.length; j++) {{
                    if (b.charAt(i - 1) === a.charAt(j - 1)) {{
                        matrix[i][j] = matrix[i - 1][j - 1];
                    }} else {{
                        matrix[i][j] = Math.min(
                            matrix[i - 1][j - 1] + 1,
                            matrix[i][j - 1] + 1,
                            matrix[i - 1][j] + 1
                        );
                    }}
                }}
            }}
            return 1 - matrix[b.length][a.length] / Math.max(a.length, b.length);
        }}

        function showResult(isCorrect, correctAnswer) {{
            const resultDiv = document.getElementById('result');
            if (isCorrect) {{
                resultDiv.innerHTML = `<div class="result correct">✅ Правильно!</div>`;
            }} else {{
                resultDiv.innerHTML = `<div class="result incorrect">❌ Неправильно. Правильный ответ: ${{correctAnswer}}</div>`;
            }}
        }}

        function updateProgress() {{
            const progress = ((currentTrackIndex) / quizData.tracks.length) * 100;
            document.getElementById('progressBar').style.width = progress + '%';
        }}

        function updateStats() {{
            const correctCount = answers.filter(a => a.isCorrect).length;
            const totalCount = answers.length;
            const score = correctCount * 10;
            
            document.getElementById('score').textContent = score;
            document.getElementById('correct').textContent = correctCount;
            document.getElementById('total').textContent = totalCount;
        }}

        function showFinalResults() {{
            document.getElementById('quizArea').style.display = 'none';
            document.getElementById('finalResults').style.display = 'block';
            
            const correctCount = answers.filter(a => a.isCorrect).length;
            const totalCount = answers.length;
            const successRate = totalCount > 0 ? (correctCount / totalCount * 100).toFixed(1) : 0;
            const finalScore = correctCount * 10;
            
            document.getElementById('finalStats').innerHTML = `
                <div class="stats">
                    <div class="stat">
                        <h2>${{finalScore}}</h2>
                        <p>Итоговый счет</p>
                    </div>
                    <div class="stat">
                        <h2>${{correctCount}}/${{{totalCount}}}</h2>
                        <p>Правильных ответов</p>
                    </div>
                    <div class="stat">
                        <h2>${{successRate}}%</h2>
                        <p>Успешность</p>
                    </div>
                </div>
            `;
        }}

        function downloadResults() {{
            const results = {{
                quizId: quizData.id,
                studentName: studentName,
                completedAt: new Date().toISOString(),
                answers: answers,
                totalScore: answers.filter(a => a.isCorrect).length * 10,
                successRate: answers.length > 0 ? (answers.filter(a => a.isCorrect).length / answers.length * 100) : 0
            }};
            
            const blob = new Blob([JSON.stringify(results, null, 2)], {{type: 'application/json'}});
            const url = URL.createObjectURL(blob);
            const a = document.createElement('a');
            a.href = url;
            a.download = `результаты_${{studentName}}_${{quizData.title}}.json`;
            a.click();
            URL.revokeObjectURL(url);
        }}

        // Обработка Enter в поле ответа
        document.addEventListener('DOMContentLoaded', function() {{
            document.getElementById('answerInput').addEventListener('keypress', function(e) {{
                if (e.key === 'Enter') {{
                    submitAnswer();
                }}
            }});
            
            document.getElementById('nameInput').addEventListener('keypress', function(e) {{
                if (e.key === 'Enter') {{
                    startQuiz();
                }}
            }});
        }});
    </script>
</body>
</html>
""";

        await File.WriteAllTextAsync(htmlPath, html);
    }

    private void OnPositionChanged(object? sender, TimeSpan position)
    {
        if (_currentState.CurrentTrack is not null)
        {
            _view.UpdateProgress(position, _currentState.CurrentTrack.Duration);
        }
    }

    public void Dispose()
    {
        _audioService.Dispose();
    }
}