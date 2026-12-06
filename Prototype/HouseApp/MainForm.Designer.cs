namespace HouseApp;

partial class MainForm
{
    private Label configurationLabel = null!;
    private ComboBox configurationBox = null!;
    private Button startButton = null!;
    private Button nextButton = null!;
    private ListView stepsView = null!;
    private ColumnHeader numberColumn = null!;
    private ColumnHeader stepColumn = null!;
    private ColumnHeader detailColumn = null!;
    private ProgressBar progressBar = null!;
    private Label statusLabel = null!;
    private Button prototypesButton = null!;

    private void InitializeComponent()
    {
        configurationLabel = new Label();
        configurationBox = new ComboBox();
        startButton = new Button();
        nextButton = new Button();
        stepsView = new ListView();
        numberColumn = new ColumnHeader();
        stepColumn = new ColumnHeader();
        detailColumn = new ColumnHeader();
        progressBar = new ProgressBar();
        statusLabel = new Label();
        prototypesButton = new Button();
        SuspendLayout();
        // 
        // configurationLabel
        // 
        configurationLabel.AutoSize = true;
        configurationLabel.Location = new Point(12, 17);
        configurationLabel.Name = "configurationLabel";
        configurationLabel.Size = new Size(83, 15);
        configurationLabel.TabIndex = 0;
        configurationLabel.Text = "Конфігурація:";
        // 
        // configurationBox
        // 
        configurationBox.DropDownStyle = ComboBoxStyle.DropDownList;
        configurationBox.Items.AddRange(new object[] { "Дерев’яний будинок", "Цегляний будинок" });
        configurationBox.Location = new Point(106, 13);
        configurationBox.Name = "configurationBox";
        configurationBox.Size = new Size(199, 23);
        configurationBox.TabIndex = 0;
        configurationBox.SelectedIndexChanged += ConfigurationBox_SelectedIndexChanged;
        // 
        // startButton
        // 
        startButton.Location = new Point(317, 10);
        startButton.Name = "startButton";
        startButton.Size = new Size(88, 29);
        startButton.TabIndex = 1;
        startButton.Text = "Почати";
        startButton.Click += StartButton_Click;
        // 
        // nextButton
        // 
        nextButton.Enabled = false;
        nextButton.Location = new Point(415, 10);
        nextButton.Name = "nextButton";
        nextButton.Size = new Size(135, 29);
        nextButton.TabIndex = 2;
        nextButton.Text = "Наступний крок";
        nextButton.Click += NextButton_Click;
        prototypesButton.Enabled = false;
        prototypesButton.Location = new Point(556, 10);
        prototypesButton.Name = "prototypesButton";
        prototypesButton.Size = new Size(102, 29);
        prototypesButton.TabIndex = 6;
        prototypesButton.Text = "Копії будинків";
        prototypesButton.UseVisualStyleBackColor = true;
        prototypesButton.Click += PrototypesButton_Click;
        // 
        // stepsView
        // 
        stepsView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        stepsView.Columns.AddRange(new ColumnHeader[] { numberColumn, stepColumn, detailColumn });
        stepsView.FullRowSelect = true;
        stepsView.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        stepsView.Location = new Point(12, 51);
        stepsView.Name = "stepsView";
        stepsView.Size = new Size(646, 220);
        stepsView.TabIndex = 3;
        stepsView.UseCompatibleStateImageBehavior = false;
        stepsView.View = View.Details;
        // 
        // numberColumn
        // 
        numberColumn.Text = "№";
        numberColumn.Width = 44;
        // 
        // stepColumn
        // 
        stepColumn.Text = "Етап";
        stepColumn.Width = 130;
        // 
        // detailColumn
        // 
        detailColumn.Text = "Складова будинку";
        detailColumn.Width = 466;
        // 
        // progressBar
        // 
        progressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        progressBar.Location = new Point(12, 283);
        progressBar.Maximum = 6;
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(646, 16);
        progressBar.TabIndex = 4;
        // 
        // statusLabel
        // 
        statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        statusLabel.AutoSize = true;
        statusLabel.Location = new Point(12, 309);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(0, 15);
        statusLabel.TabIndex = 5;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(670, 337);
        Controls.Add(configurationLabel);
        Controls.Add(configurationBox);
        Controls.Add(startButton);
        Controls.Add(nextButton);
        Controls.Add(stepsView);
        Controls.Add(progressBar);
        Controls.Add(statusLabel);
        Controls.Add(prototypesButton);
        MinimumSize = new Size(686, 376);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Будівельник приватних будинків";
        Load += MainForm_Load;
        ResumeLayout(false);
        PerformLayout();
    }
}
