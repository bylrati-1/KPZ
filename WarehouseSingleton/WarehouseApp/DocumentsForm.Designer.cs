namespace WarehouseApp;

partial class DocumentsForm
{
    private TextBox logTextBox = null!;
    private TextBox savedPath = null!;
    private Label logLabel = null!;
    private Label pathLabel = null!;
    private Button saveButton = null!;
    private Button refreshButton = null!;
    private Button closeButton = null!;

    private void InitializeComponent()
    {
        logTextBox = new TextBox();
        savedPath = new TextBox();
        logLabel = new Label();
        pathLabel = new Label();
        saveButton = new Button();
        refreshButton = new Button();
        closeButton = new Button();
        SuspendLayout();
        // 
        // logTextBox
        // 
        logTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        logTextBox.Location = new Point(12, 34);
        logTextBox.Multiline = true;
        logTextBox.Name = "logTextBox";
        logTextBox.ReadOnly = true;
        logTextBox.ScrollBars = ScrollBars.Both;
        logTextBox.Size = new Size(600, 236);
        logTextBox.TabIndex = 0;
        logTextBox.WordWrap = false;
        // 
        // savedPath
        // 
        savedPath.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        savedPath.Location = new Point(88, 282);
        savedPath.Name = "savedPath";
        savedPath.ReadOnly = true;
        savedPath.Size = new Size(524, 23);
        savedPath.TabIndex = 1;
        // 
        // logLabel
        // 
        logLabel.AutoSize = true;
        logLabel.Location = new Point(12, 12);
        logLabel.Name = "logLabel";
        logLabel.Size = new Size(70, 15);
        logLabel.TabIndex = 0;
        logLabel.Text = "Журнал дій";
        // 
        // pathLabel
        // 
        pathLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        pathLabel.AutoSize = true;
        pathLabel.Location = new Point(12, 285);
        pathLabel.Name = "pathLabel";
        pathLabel.Size = new Size(67, 15);
        pathLabel.TabIndex = 1;
        pathLabel.Text = "Файл звіту:";
        // 
        // saveButton
        // 
        saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        saveButton.Location = new Point(12, 317);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(120, 29);
        saveButton.TabIndex = 2;
        saveButton.Text = "Зберегти звіт";
        saveButton.Click += SaveButton_Click;
        // 
        // refreshButton
        // 
        refreshButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        refreshButton.Location = new Point(140, 317);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(133, 29);
        refreshButton.TabIndex = 3;
        refreshButton.Text = "Оновити журнал";
        refreshButton.Click += RefreshButton_Click;
        // 
        // closeButton
        // 
        closeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        closeButton.DialogResult = DialogResult.Cancel;
        closeButton.Location = new Point(525, 317);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(87, 29);
        closeButton.TabIndex = 4;
        closeButton.Text = "Закрити";
        // 
        // DocumentsForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = closeButton;
        ClientSize = new Size(624, 358);
        Controls.Add(logLabel);
        Controls.Add(logTextBox);
        Controls.Add(pathLabel);
        Controls.Add(savedPath);
        Controls.Add(saveButton);
        Controls.Add(refreshButton);
        Controls.Add(closeButton);
        MinimumSize = new Size(640, 397);
        Name = "DocumentsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Документи і журнал";
        FormClosed += DocumentsForm_FormClosed;
        Load += DocumentsForm_Load;
        Shown += DocumentsForm_Shown;
        ResumeLayout(false);
        PerformLayout();
    }
}
