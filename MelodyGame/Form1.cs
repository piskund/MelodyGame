using MelodyGame.Models;
using MelodyGame.Presenters;
using Microsoft.Extensions.Options;
using MelodyGame.Configuration;
using MelodyGame.Forms;

namespace MelodyGame;

/// <summary>
/// Современная WinForms форма с file-scoped namespace и реализацией MVP
/// </summary>
public partial class Form1 : Form, IMelodyGameView
{
    private readonly MelodyGamePresenter _presenter;
    private readonly AppSettings _appSettings;
    private readonly ILogger<Form1> _logger;

    // События для MVP паттерна
    public event EventHandler? PlayRequested;
    public event EventHandler? StopRequested; 
    public event EventHandler? LoadMusicRequested;
    public event EventHandler? ResetStatsRequested;
    public event EventHandler? AddFilesRequested;
    public event EventHandler? RemoveTrackRequested;
    public event EventHandler? SaveLibraryRequested;
    public event EventHandler? LoadLibraryRequested;
    public event EventHandler? CreateQuizRequested;

    public Form1(
        MelodyGamePresenter presenter,
        IOptions<AppSettings> appSettings,
        ILogger<Form1> logger)
    {
        _presenter = presenter;
        _appSettings = appSettings.Value;
        _logger = logger;
        
        InitializeComponent();
        InitializeView();
    }

    private void InitializeView()
    {
        btnStop.Enabled = false;
        progressBar.Visible = false;
        
        if (_appSettings.AutoShowTrackList)
        {
            lstTracks.Visible = true;
        }
        
        _logger.LogInformation("Form initialized with MVP pattern");
    }

    // Обработчики событий UI -> вызывают события для Presenter
    private void btnPlay_Click(object sender, EventArgs e) => 
        PlayRequested?.Invoke(this, EventArgs.Empty);

    private void btnStop_Click(object sender, EventArgs e) => 
        StopRequested?.Invoke(this, EventArgs.Empty);

    private void btnLoadMusic_Click(object sender, EventArgs e) => 
        LoadMusicRequested?.Invoke(this, EventArgs.Empty);

    private void btnResetStats_Click(object sender, EventArgs e) => 
        ResetStatsRequested?.Invoke(this, EventArgs.Empty);

    private void btnAddFiles_Click(object sender, EventArgs e) => 
        AddFilesRequested?.Invoke(this, EventArgs.Empty);

    private void btnRemoveTrack_Click(object sender, EventArgs e) => 
        RemoveTrackRequested?.Invoke(this, EventArgs.Empty);

    private void btnSaveLibrary_Click(object sender, EventArgs e) => 
        SaveLibraryRequested?.Invoke(this, EventArgs.Empty);

    private void btnLoadLibrary_Click(object sender, EventArgs e) => 
        LoadLibraryRequested?.Invoke(this, EventArgs.Empty);

    private void btnCreateQuiz_Click(object sender, EventArgs e) => 
        CreateQuizRequested?.Invoke(this, EventArgs.Empty);

    // Реализация интерфейса IMelodyGameView
    public void UpdateGameState(GameState gameState)
    {
        if (InvokeRequired)
        {
            Invoke(() => UpdateGameState(gameState));
            return;
        }

        btnPlay.Enabled = gameState.IsLoaded && !gameState.IsPlaying;
        btnStop.Enabled = gameState.IsPlaying;
        
        // Обновляем список треков
        if (gameState.IsLoaded)
        {
            lstTracks.Items.Clear();
            foreach (var track in gameState.AvailableTracks)
            {
                lstTracks.Items.Add(track.DisplayName);
            }
            
            lblTrackName.Text = gameState.IsPlaying 
                ? "🎵 Слушайте мелодию... Нажмите STOP чтобы увидеть название! 🎵"
                : $"Загружено {gameState.AvailableTracks.Count} треков. Нажмите PLAY для начала!";
                
            lblTrackName.ForeColor = gameState.IsPlaying ? Color.Red : Color.Black;
        }
        
        progressBar.Visible = gameState.IsPlaying;
    }

    public void ShowTrackName(string trackName)
    {
        if (InvokeRequired)
        {
            Invoke(() => ShowTrackName(trackName));
            return;
        }

        lblTrackName.Text = $"🎼 НАЗВАНИЕ ТРЕКА: {trackName} 🎼";
        lblTrackName.ForeColor = Color.Blue;
        
        _logger.LogInformation("Showing track name: {TrackName}", trackName);
    }

    public void ShowLoadingIndicator(bool isLoading)
    {
        if (InvokeRequired)
        {
            Invoke(() => ShowLoadingIndicator(isLoading));
            return;
        }

        btnLoadMusic.Enabled = !isLoading;
        lblTrackName.Text = isLoading 
            ? "⏳ Загрузка музыкальных файлов..." 
            : lblTrackName.Text;
    }

    public void ShowError(string message)
    {
        if (InvokeRequired)
        {
            Invoke(() => ShowError(message));
            return;
        }

        MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        _logger.LogError("Showing error to user: {Message}", message);
    }

    public void UpdateProgress(TimeSpan current, TimeSpan total)
    {
        if (InvokeRequired)
        {
            Invoke(() => UpdateProgress(current, total));
            return;
        }

        if (total.TotalSeconds > 0)
        {
            progressBar.Maximum = (int)total.TotalSeconds;
            progressBar.Value = Math.Min((int)current.TotalSeconds, progressBar.Maximum);
        }
    }

    public async Task<string?> SelectMusicFolderAsync()
    {
        using var folderDialog = new FolderBrowserDialog
        {
            Description = "Выберите папку с музыкальными файлами",
            UseDescriptionForTitle = true,
            SelectedPath = _appSettings.DefaultMusicFolder
        };

        return await Task.FromResult(
            folderDialog.ShowDialog() == DialogResult.OK 
                ? folderDialog.SelectedPath 
                : null);
    }

    public async Task<string?> GetStudentAnswerAsync()
    {
        if (InvokeRequired)
        {
            return await Task.FromResult(Invoke(() => GetStudentAnswerAsync().Result));
        }

        using var dialog = new StudentAnswerDialog();
        var result = dialog.ShowDialog(this);
        
        return await Task.FromResult(
            result == DialogResult.OK 
                ? dialog.StudentAnswer 
                : null);
    }

    public void ShowAnswerResult(StudentAnswer answer)
    {
        if (InvokeRequired)
        {
            Invoke(() => ShowAnswerResult(answer));
            return;
        }

        var resultText = answer.IsCorrect
            ? $"🎉 ПРАВИЛЬНО! 🎉\nВы угадали: \"{answer.GuessedName}\"\nЭто действительно: \"{answer.ActualName}\""
            : $"❌ Неправильно!\nВы ответили: \"{answer.GuessedName}\"\nПравильный ответ: \"{answer.ActualName}\"";

        var icon = answer.IsCorrect ? MessageBoxIcon.Information : MessageBoxIcon.Warning;
        var title = answer.IsCorrect ? "Отличный результат!" : "Попробуйте еще раз!";

        MessageBox.Show(resultText, title, MessageBoxButtons.OK, icon);
        
        _logger.LogInformation("Showing answer result: {IsCorrect}, Guessed: {Guessed}, Actual: {Actual}", 
            answer.IsCorrect, answer.GuessedName, answer.ActualName);
    }

    public void UpdateStatistics(GameStatistics statistics)
    {
        if (InvokeRequired)
        {
            Invoke(() => UpdateStatistics(statistics));
            return;
        }

        lblScore.Text = $"🏆 Очки: {statistics.Score}";
        lblCorrectAnswers.Text = $"✅ Правильно: {statistics.CorrectAnswers}";
        lblTotalAttempts.Text = $"🎯 Всего попыток: {statistics.TotalAttempts}";
        lblSuccessRate.Text = $"📈 Успешность: {statistics.SuccessRate:F1}%";
        
        // Цветовая индикация успешности
        var successColor = statistics.SuccessRate switch
        {
            >= 80 => Color.Green,
            >= 60 => Color.Orange,
            _ => Color.Red
        };
        
        lblSuccessRate.ForeColor = statistics.TotalAttempts > 0 ? successColor : Color.Black;
        
        _logger.LogDebug("Updated statistics display: Score={Score}, Success={Success}%", 
            statistics.Score, statistics.SuccessRate);
    }

    public async Task<string[]> SelectMusicFilesAsync()
    {
        using var openFileDialog = new OpenFileDialog
        {
            Title = "Выберите музыкальные файлы",
            Filter = "Музыкальные файлы|*.mp3;*.wav;*.m4a;*.flac;*.wma|Все файлы|*.*",
            Multiselect = true
        };

        return await Task.FromResult(
            openFileDialog.ShowDialog() == DialogResult.OK 
                ? openFileDialog.FileNames 
                : Array.Empty<string>());
    }

    public async Task<string?> SelectSaveLibraryFileAsync()
    {
        using var saveFileDialog = new SaveFileDialog
        {
            Title = "Сохранить библиотеку треков",
            Filter = "Библиотека треков|*.musiclib|JSON файлы|*.json|Все файлы|*.*",
            DefaultExt = "musiclib",
            AddExtension = true
        };

        return await Task.FromResult(
            saveFileDialog.ShowDialog() == DialogResult.OK 
                ? saveFileDialog.FileName 
                : null);
    }

    public async Task<string?> SelectLoadLibraryFileAsync()
    {
        using var openFileDialog = new OpenFileDialog
        {
            Title = "Загрузить библиотеку треков",
            Filter = "Библиотека треков|*.musiclib|JSON файлы|*.json|Все файлы|*.*"
        };

        return await Task.FromResult(
            openFileDialog.ShowDialog() == DialogResult.OK 
                ? openFileDialog.FileName 
                : null);
    }

    public string? GetSelectedTrackPath()
    {
        if (lstTracks.SelectedIndex < 0 || lstTracks.SelectedItem == null)
            return null;

        var selectedDisplayName = lstTracks.SelectedItem.ToString();
        
        // Найдем трек по отображаемому имени (это не идеально, но работает для демо)
        // В реальном приложении лучше хранить привязку к объектам треков
        var trackName = selectedDisplayName?.Replace("🎵 ", "").Trim();
        
        return $"track_{lstTracks.SelectedIndex}_{trackName}"; // Простая имитация пути
    }

    public async Task<(string title, string teacherName, string filePath)?> GetQuizDetailsAsync()
    {
        using var dialog = new Form
        {
            Text = "Создание квиза для ученика",
            Size = new Size(400, 250),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var lblTitle = new Label { Text = "Название квиза:", Location = new Point(20, 20), Size = new Size(100, 20) };
        var txtTitle = new TextBox { Location = new Point(20, 45), Size = new Size(340, 25), Text = "Урок музыки" };
        
        var lblTeacher = new Label { Text = "Имя учителя:", Location = new Point(20, 80), Size = new Size(100, 20) };
        var txtTeacher = new TextBox { Location = new Point(20, 105), Size = new Size(340, 25), Text = "Учитель музыки" };

        var btnOk = new Button { Text = "Создать", Location = new Point(200, 150), Size = new Size(80, 30), DialogResult = DialogResult.OK };
        var btnCancel = new Button { Text = "Отмена", Location = new Point(290, 150), Size = new Size(80, 30), DialogResult = DialogResult.Cancel };

        dialog.Controls.AddRange(new Control[] { lblTitle, txtTitle, lblTeacher, txtTeacher, btnOk, btnCancel });
        dialog.AcceptButton = btnOk;
        dialog.CancelButton = btnCancel;

        if (await Task.FromResult(dialog.ShowDialog(this)) == DialogResult.OK)
        {
            using var saveDialog = new SaveFileDialog
            {
                Title = "Сохранить квиз",
                Filter = "Квиз файлы|*.quiz|Все файлы|*.*",
                DefaultExt = "quiz",
                AddExtension = true,
                FileName = $"{txtTitle.Text}.quiz"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                return (txtTitle.Text.Trim(), txtTeacher.Text.Trim(), saveDialog.FileName);
            }
        }

        return null;
    }

}
