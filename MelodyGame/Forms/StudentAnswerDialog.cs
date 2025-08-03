namespace MelodyGame.Forms;

/// <summary>
/// Диалог для ввода ответа ученика
/// </summary>
public partial class StudentAnswerDialog : Form
{
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string StudentAnswer { get; private set; } = string.Empty;

    public StudentAnswerDialog()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.txtAnswer = new TextBox();
        this.btnSubmit = new Button();
        this.btnSkip = new Button();
        this.lblPrompt = new Label();
        this.SuspendLayout();
        
        // 
        // lblPrompt
        // 
        this.lblPrompt.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
        this.lblPrompt.Location = new Point(20, 20);
        this.lblPrompt.Name = "lblPrompt";
        this.lblPrompt.Size = new Size(360, 60);
        this.lblPrompt.TabIndex = 0;
        this.lblPrompt.Text = "🎵 Как называется эта мелодия? 🎵\nВведите ваш ответ:";
        this.lblPrompt.TextAlign = ContentAlignment.MiddleCenter;
        
        // 
        // txtAnswer
        // 
        this.txtAnswer.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point);
        this.txtAnswer.Location = new Point(20, 90);
        this.txtAnswer.Name = "txtAnswer";
        this.txtAnswer.Size = new Size(360, 24);
        this.txtAnswer.TabIndex = 1;
        this.txtAnswer.KeyDown += TxtAnswer_KeyDown;
        
        // 
        // btnSubmit
        // 
        this.btnSubmit.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point);
        this.btnSubmit.Location = new Point(90, 130);
        this.btnSubmit.Name = "btnSubmit";
        this.btnSubmit.Size = new Size(100, 35);
        this.btnSubmit.TabIndex = 2;
        this.btnSubmit.Text = "✓ Ответить";
        this.btnSubmit.UseVisualStyleBackColor = true;
        this.btnSubmit.Click += BtnSubmit_Click;
        
        // 
        // btnSkip
        // 
        this.btnSkip.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point);
        this.btnSkip.Location = new Point(210, 130);
        this.btnSkip.Name = "btnSkip";
        this.btnSkip.Size = new Size(100, 35);
        this.btnSkip.TabIndex = 3;
        this.btnSkip.Text = "⏭ Пропустить";
        this.btnSkip.UseVisualStyleBackColor = true;
        this.btnSkip.Click += BtnSkip_Click;
        
        // 
        // StudentAnswerDialog
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(400, 180);
        this.Controls.Add(this.btnSkip);
        this.Controls.Add(this.btnSubmit);
        this.Controls.Add(this.txtAnswer);
        this.Controls.Add(this.lblPrompt);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "StudentAnswerDialog";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Угадай мелодию!";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private void TxtAnswer_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            BtnSubmit_Click(this, EventArgs.Empty);
        }
    }

    private void BtnSubmit_Click(object? sender, EventArgs e)
    {
        StudentAnswer = txtAnswer.Text.Trim();
        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    private void BtnSkip_Click(object? sender, EventArgs e)
    {
        StudentAnswer = string.Empty;
        this.DialogResult = DialogResult.Cancel;
        this.Close();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        txtAnswer.Focus();
    }

    private TextBox txtAnswer = null!;
    private Button btnSubmit = null!;
    private Button btnSkip = null!;
    private Label lblPrompt = null!;
}