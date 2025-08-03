namespace MelodyGame;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _presenter?.Dispose();
            if (components != null)
            {
                components.Dispose();
            }
        }
        base.Dispose(disposing);
    }

    private System.Windows.Forms.Button btnPlay;
    private System.Windows.Forms.Button btnStop;
    private System.Windows.Forms.Label lblTrackName;
    private System.Windows.Forms.Button btnLoadMusic;
    private System.Windows.Forms.ListBox lstTracks;
    private System.Windows.Forms.Label lblInstructions;
    private System.Windows.Forms.ProgressBar progressBar;
    private System.Windows.Forms.GroupBox grpStatistics;
    private System.Windows.Forms.Label lblScore;
    private System.Windows.Forms.Label lblCorrectAnswers;
    private System.Windows.Forms.Label lblTotalAttempts;
    private System.Windows.Forms.Label lblSuccessRate;
    private System.Windows.Forms.Button btnResetStats;
    private System.Windows.Forms.Button btnAddFiles;
    private System.Windows.Forms.Button btnRemoveTrack;
    private System.Windows.Forms.Button btnSaveLibrary;
    private System.Windows.Forms.Button btnLoadLibrary;
    private System.Windows.Forms.Button btnCreateQuiz;

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.btnPlay = new System.Windows.Forms.Button();
        this.btnStop = new System.Windows.Forms.Button();
        this.lblTrackName = new System.Windows.Forms.Label();
        this.btnLoadMusic = new System.Windows.Forms.Button();
        this.lstTracks = new System.Windows.Forms.ListBox();
        this.lblInstructions = new System.Windows.Forms.Label();
        this.progressBar = new System.Windows.Forms.ProgressBar();
        this.grpStatistics = new System.Windows.Forms.GroupBox();
        this.lblScore = new System.Windows.Forms.Label();
        this.lblCorrectAnswers = new System.Windows.Forms.Label();
        this.lblTotalAttempts = new System.Windows.Forms.Label();
        this.lblSuccessRate = new System.Windows.Forms.Label();
        this.btnResetStats = new System.Windows.Forms.Button();
        this.btnAddFiles = new System.Windows.Forms.Button();
        this.btnRemoveTrack = new System.Windows.Forms.Button();
        this.btnSaveLibrary = new System.Windows.Forms.Button();
        this.btnLoadLibrary = new System.Windows.Forms.Button();
        this.btnCreateQuiz = new System.Windows.Forms.Button();
        this.grpStatistics.SuspendLayout();
        this.SuspendLayout();
        // 
        // btnPlay
        // 
        this.btnPlay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnPlay.Location = new System.Drawing.Point(100, 200);
        this.btnPlay.Name = "btnPlay";
        this.btnPlay.Size = new System.Drawing.Size(100, 50);
        this.btnPlay.TabIndex = 0;
        this.btnPlay.Text = "▶ PLAY";
        this.btnPlay.UseVisualStyleBackColor = true;
        this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
        // 
        // btnStop
        // 
        this.btnStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnStop.Location = new System.Drawing.Point(220, 200);
        this.btnStop.Name = "btnStop";
        this.btnStop.Size = new System.Drawing.Size(100, 50);
        this.btnStop.TabIndex = 1;
        this.btnStop.Text = "⏹ STOP";
        this.btnStop.UseVisualStyleBackColor = true;
        this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
        // 
        // lblTrackName
        // 
        this.lblTrackName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTrackName.ForeColor = System.Drawing.Color.Blue;
        this.lblTrackName.Location = new System.Drawing.Point(50, 280);
        this.lblTrackName.Name = "lblTrackName";
        this.lblTrackName.Size = new System.Drawing.Size(700, 60);
        this.lblTrackName.TabIndex = 2;
        this.lblTrackName.Text = "Название трека появится после нажатия STOP";
        this.lblTrackName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // btnLoadMusic
        // 
        this.btnLoadMusic.Location = new System.Drawing.Point(50, 310);
        this.btnLoadMusic.Name = "btnLoadMusic";
        this.btnLoadMusic.Size = new System.Drawing.Size(120, 30);
        this.btnLoadMusic.TabIndex = 3;
        this.btnLoadMusic.Text = "📁 Загрузить папку";
        this.btnLoadMusic.UseVisualStyleBackColor = true;
        this.btnLoadMusic.Click += new System.EventHandler(this.btnLoadMusic_Click);
        // 
        // lstTracks
        // 
        this.lstTracks.FormattingEnabled = true;
        this.lstTracks.ItemHeight = 15;
        this.lstTracks.Location = new System.Drawing.Point(500, 50);
        this.lstTracks.Name = "lstTracks";
        this.lstTracks.Size = new System.Drawing.Size(250, 139);
        this.lstTracks.TabIndex = 4;
        this.lstTracks.Visible = false;
        // 
        // lblInstructions
        // 
        this.lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblInstructions.Location = new System.Drawing.Point(50, 30);
        this.lblInstructions.Name = "lblInstructions";
        this.lblInstructions.Size = new System.Drawing.Size(700, 80);
        this.lblInstructions.TabIndex = 5;
        this.lblInstructions.Text = "🎵 УЧЕБНАЯ ИГРА 🎵\r\nПроверь, знаешь ли ты мелодии!\r\n\r\nНажми PLAY, слушай мелодию, затем STOP чтобы увидеть название";
        this.lblInstructions.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // progressBar
        // 
        this.progressBar.Location = new System.Drawing.Point(100, 170);
        this.progressBar.Name = "progressBar";
        this.progressBar.Size = new System.Drawing.Size(220, 20);
        this.progressBar.TabIndex = 6;
        // 
        // grpStatistics
        // 
        this.grpStatistics.Controls.Add(this.lblScore);
        this.grpStatistics.Controls.Add(this.lblCorrectAnswers);
        this.grpStatistics.Controls.Add(this.lblTotalAttempts);
        this.grpStatistics.Controls.Add(this.lblSuccessRate);
        this.grpStatistics.Controls.Add(this.btnResetStats);
        this.grpStatistics.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grpStatistics.Location = new System.Drawing.Point(50, 350);
        this.grpStatistics.Name = "grpStatistics";
        this.grpStatistics.Size = new System.Drawing.Size(350, 120);
        this.grpStatistics.TabIndex = 7;
        this.grpStatistics.TabStop = false;
        this.grpStatistics.Text = "📊 Статистика ученика";
        // 
        // lblScore
        // 
        this.lblScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblScore.Location = new System.Drawing.Point(10, 25);
        this.lblScore.Name = "lblScore";
        this.lblScore.Size = new System.Drawing.Size(150, 20);
        this.lblScore.TabIndex = 0;
        this.lblScore.Text = "🏆 Очки: 0";
        // 
        // lblCorrectAnswers
        // 
        this.lblCorrectAnswers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblCorrectAnswers.Location = new System.Drawing.Point(10, 50);
        this.lblCorrectAnswers.Name = "lblCorrectAnswers";
        this.lblCorrectAnswers.Size = new System.Drawing.Size(150, 20);
        this.lblCorrectAnswers.TabIndex = 1;
        this.lblCorrectAnswers.Text = "✅ Правильно: 0";
        // 
        // lblTotalAttempts
        // 
        this.lblTotalAttempts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblTotalAttempts.Location = new System.Drawing.Point(180, 25);
        this.lblTotalAttempts.Name = "lblTotalAttempts";
        this.lblTotalAttempts.Size = new System.Drawing.Size(150, 20);
        this.lblTotalAttempts.TabIndex = 2;
        this.lblTotalAttempts.Text = "🎯 Всего попыток: 0";
        // 
        // lblSuccessRate
        // 
        this.lblSuccessRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSuccessRate.Location = new System.Drawing.Point(180, 50);
        this.lblSuccessRate.Name = "lblSuccessRate";
        this.lblSuccessRate.Size = new System.Drawing.Size(150, 20);
        this.lblSuccessRate.TabIndex = 3;
        this.lblSuccessRate.Text = "📈 Успешность: 0%";
        // 
        // btnResetStats
        // 
        this.btnResetStats.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnResetStats.Location = new System.Drawing.Point(120, 80);
        this.btnResetStats.Name = "btnResetStats";
        this.btnResetStats.Size = new System.Drawing.Size(110, 25);
        this.btnResetStats.TabIndex = 4;
        this.btnResetStats.Text = "🔄 Сбросить";
        this.btnResetStats.UseVisualStyleBackColor = true;
        this.btnResetStats.Click += new System.EventHandler(this.btnResetStats_Click);
        // 
        // btnAddFiles
        // 
        this.btnAddFiles.Location = new System.Drawing.Point(180, 310);
        this.btnAddFiles.Name = "btnAddFiles";
        this.btnAddFiles.Size = new System.Drawing.Size(120, 30);
        this.btnAddFiles.TabIndex = 8;
        this.btnAddFiles.Text = "➕ Добавить файлы";
        this.btnAddFiles.UseVisualStyleBackColor = true;
        this.btnAddFiles.Click += new System.EventHandler(this.btnAddFiles_Click);
        // 
        // btnRemoveTrack
        // 
        this.btnRemoveTrack.Location = new System.Drawing.Point(610, 200);
        this.btnRemoveTrack.Name = "btnRemoveTrack";
        this.btnRemoveTrack.Size = new System.Drawing.Size(120, 30);
        this.btnRemoveTrack.TabIndex = 9;
        this.btnRemoveTrack.Text = "🗑 Удалить трек";
        this.btnRemoveTrack.UseVisualStyleBackColor = true;
        this.btnRemoveTrack.Click += new System.EventHandler(this.btnRemoveTrack_Click);
        // 
        // btnSaveLibrary
        // 
        this.btnSaveLibrary.Location = new System.Drawing.Point(450, 350);
        this.btnSaveLibrary.Name = "btnSaveLibrary";
        this.btnSaveLibrary.Size = new System.Drawing.Size(140, 30);
        this.btnSaveLibrary.TabIndex = 10;
        this.btnSaveLibrary.Text = "💾 Сохранить библиотеку";
        this.btnSaveLibrary.UseVisualStyleBackColor = true;
        this.btnSaveLibrary.Click += new System.EventHandler(this.btnSaveLibrary_Click);
        // 
        // btnLoadLibrary
        // 
        this.btnLoadLibrary.Location = new System.Drawing.Point(450, 390);
        this.btnLoadLibrary.Name = "btnLoadLibrary";
        this.btnLoadLibrary.Size = new System.Drawing.Size(140, 30);
        this.btnLoadLibrary.TabIndex = 11;
        this.btnLoadLibrary.Text = "📖 Загрузить библиотеку";
        this.btnLoadLibrary.UseVisualStyleBackColor = true;
        this.btnLoadLibrary.Click += new System.EventHandler(this.btnLoadLibrary_Click);
        // 
        // btnCreateQuiz
        // 
        this.btnCreateQuiz.BackColor = System.Drawing.Color.LightGreen;
        this.btnCreateQuiz.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnCreateQuiz.Location = new System.Drawing.Point(450, 430);
        this.btnCreateQuiz.Name = "btnCreateQuiz";
        this.btnCreateQuiz.Size = new System.Drawing.Size(140, 40);
        this.btnCreateQuiz.TabIndex = 12;
        this.btnCreateQuiz.Text = "🎯 Создать квиз для ученика";
        this.btnCreateQuiz.UseVisualStyleBackColor = false;
        this.btnCreateQuiz.Click += new System.EventHandler(this.btnCreateQuiz_Click);
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 530);
        this.Controls.Add(this.btnCreateQuiz);
        this.Controls.Add(this.btnLoadLibrary);
        this.Controls.Add(this.btnSaveLibrary);
        this.Controls.Add(this.btnRemoveTrack);
        this.Controls.Add(this.btnAddFiles);
        this.Controls.Add(this.grpStatistics);
        this.Controls.Add(this.progressBar);
        this.Controls.Add(this.lblInstructions);
        this.Controls.Add(this.lstTracks);
        this.Controls.Add(this.btnLoadMusic);
        this.Controls.Add(this.lblTrackName);
        this.Controls.Add(this.btnStop);
        this.Controls.Add(this.btnPlay);
        this.Name = "Form1";
        this.Text = "Игра - Угадай мелодию";
        this.grpStatistics.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion
}
