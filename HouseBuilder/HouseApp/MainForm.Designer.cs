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
        SuspendLayout();

        configurationLabel.Name = "configurationLabel";
        configurationLabel.Text = "Конфігурація:";
        configurationLabel.Location = new Point(12, 17);
        configurationLabel.AutoSize = true;

        configurationBox.Name = "configurationBox";
        configurationBox.DropDownStyle = ComboBoxStyle.DropDownList;
        configurationBox.Items.AddRange(new object[] { "Дерев’яний будинок", "Цегляний будинок" });
        configurationBox.Location = new Point(106, 13);
        configurationBox.Size = new Size(199, 23);
        configurationBox.TabIndex = 0;
        configurationBox.SelectedIndexChanged += ConfigurationBox_SelectedIndexChanged;

        startButton.Name = "startButton";
        startButton.Text = "Почати";
        startButton.Location = new Point(317, 10);
        startButton.Size = new Size(88, 29);
        startButton.TabIndex = 1;
        startButton.Click += StartButton_Click;

        nextButton.Name = "nextButton";
        nextButton.Text = "Наступний крок";
        nextButton.Location = new Point(415, 10);
        nextButton.Size = new Size(135, 29);
        nextButton.Enabled = false;
        nextButton.TabIndex = 2;
        nextButton.Click += NextButton_Click;

        numberColumn.Text = "№";
        numberColumn.Width = 44;
        stepColumn.Text = "Етап";
        stepColumn.Width = 130;
        detailColumn.Text = "Складова будинку";
        detailColumn.Width = 466;
        stepsView.Name = "stepsView";
        stepsView.Location = new Point(12, 51);
        stepsView.Size = new Size(646, 220);
        stepsView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        stepsView.View = View.Details;
        stepsView.FullRowSelect = true;
        stepsView.UseCompatibleStateImageBehavior = false;
        stepsView.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        stepsView.Columns.AddRange(new ColumnHeader[] { numberColumn, stepColumn, detailColumn });
        stepsView.TabIndex = 3;

        progressBar.Name = "progressBar";
        progressBar.Location = new Point(12, 283);
        progressBar.Size = new Size(646, 16);
        progressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        progressBar.Maximum = HouseLibrary.ConstructionDirector.TotalSteps;

        statusLabel.Name = "statusLabel";
        statusLabel.Location = new Point(12, 309);
        statusLabel.AutoSize = true;
        statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(670, 337);
        MinimumSize = new Size(686, 376);
        Controls.AddRange(new Control[] {
            configurationLabel, configurationBox, startButton, nextButton,
            stepsView, progressBar, statusLabel
        });
        StartPosition = FormStartPosition.CenterScreen;
        Name = "MainForm";
        Text = "Будівельник приватних будинків";
        ResumeLayout(false);
        PerformLayout();
    }
}
