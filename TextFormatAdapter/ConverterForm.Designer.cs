#nullable disable

namespace TextFormatAdapter;

partial class ConverterForm
{
    private RichTextBox editor;
    private ComboBox output;
    private ToolStripStatusLabel status;
    private Button openButton;
    private Button saveButton;
    private Label outputLabel;
    private FlowLayoutPanel toolbar;
    private StatusStrip footer;
    private TableLayoutPanel layout;

    private void InitializeComponent()
    {
        editor = new RichTextBox();
        output = new ComboBox();
        status = new ToolStripStatusLabel();
        openButton = new Button();
        saveButton = new Button();
        outputLabel = new Label();
        toolbar = new FlowLayoutPanel();
        footer = new StatusStrip();
        layout = new TableLayoutPanel();
        toolbar.SuspendLayout();
        footer.SuspendLayout();
        layout.SuspendLayout();
        SuspendLayout();
        // 
        // editor
        // 
        editor.AcceptsTab = true;
        editor.DetectUrls = false;
        editor.Dock = DockStyle.Fill;
        editor.Font = new Font("Consolas", 11F);
        editor.Location = new Point(3, 64);
        editor.Name = "editor";
        editor.Size = new Size(814, 417);
        editor.TabIndex = 1;
        editor.Text = "";
        editor.WordWrap = false;
        // 
        // output
        // 
        output.DropDownStyle = ComboBoxStyle.DropDownList;
        output.Location = new Point(356, 11);
        output.Name = "output";
        output.Size = new Size(180, 31);
        output.TabIndex = 2;
        // 
        // status
        // 
        status.Name = "status";
        status.Size = new Size(242, 20);
        status.Text = "Відкрийте файл або введіть текст.";
        // 
        // openButton
        // 
        openButton.AutoSize = true;
        openButton.Location = new Point(11, 11);
        openButton.Name = "openButton";
        openButton.Size = new Size(145, 33);
        openButton.TabIndex = 0;
        openButton.Text = "Відкрити файл…";
        openButton.Click += OpenButton_Click;
        // 
        // saveButton
        // 
        saveButton.AutoSize = true;
        saveButton.Location = new Point(542, 11);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(125, 33);
        saveButton.TabIndex = 3;
        saveButton.Text = "Зберегти як…";
        saveButton.Click += SaveButton_Click;
        // 
        // outputLabel
        // 
        outputLabel.AutoSize = true;
        outputLabel.Location = new Point(177, 15);
        outputLabel.Margin = new Padding(18, 7, 4, 0);
        outputLabel.Name = "outputLabel";
        outputLabel.Size = new Size(172, 23);
        outputLabel.TabIndex = 1;
        outputLabel.Text = "Формат збереження";
        // 
        // toolbar
        // 
        toolbar.AutoSize = true;
        toolbar.Controls.Add(openButton);
        toolbar.Controls.Add(outputLabel);
        toolbar.Controls.Add(output);
        toolbar.Controls.Add(saveButton);
        toolbar.Dock = DockStyle.Fill;
        toolbar.Location = new Point(3, 3);
        toolbar.Name = "toolbar";
        toolbar.Padding = new Padding(8);
        toolbar.Size = new Size(814, 55);
        toolbar.TabIndex = 0;
        toolbar.WrapContents = false;
        // 
        // footer
        // 
        footer.ImageScalingSize = new Size(20, 20);
        footer.Items.AddRange(new ToolStripItem[] { status });
        footer.Location = new Point(0, 484);
        footer.Name = "footer";
        footer.Size = new Size(820, 26);
        footer.TabIndex = 2;
        // 
        // layout
        // 
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(editor, 0, 1);
        layout.Controls.Add(footer, 0, 2);
        layout.Dock = DockStyle.Fill;
        layout.Location = new Point(0, 0);
        layout.Name = "layout";
        layout.RowCount = 3;
        layout.RowStyles.Add(new RowStyle());
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle());
        layout.Size = new Size(820, 510);
        layout.TabIndex = 0;
        // 
        // ConverterForm
        // 
        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(820, 510);
        Controls.Add(layout);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(620, 340);
        Name = "ConverterForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Адаптер текстових форматів";
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        footer.ResumeLayout(false);
        footer.PerformLayout();
        layout.ResumeLayout(false);
        layout.PerformLayout();
        ResumeLayout(false);
    }
}
