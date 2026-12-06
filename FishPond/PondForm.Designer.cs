#nullable disable

namespace FishPond;

partial class PondForm
{
    private System.ComponentModel.IContainer components;
    private PondView pondView;
    private ComboBox preset;
    private Button pause;
    private Label counts;
    private Label presetLabel;
    private FlowLayoutPanel toolbar;
    private TableLayoutPanel layout;
    private System.Windows.Forms.Timer animation;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pondView = new PondView();
        preset = new ComboBox();
        pause = new Button();
        counts = new Label();
        presetLabel = new Label();
        toolbar = new FlowLayoutPanel();
        layout = new TableLayoutPanel();
        animation = new System.Windows.Forms.Timer(components);
        toolbar.SuspendLayout();
        layout.SuspendLayout();
        SuspendLayout();
        // 
        // pondView
        // 
        pondView.BackColor = Color.FromArgb(9, 41, 59);
        pondView.Dock = DockStyle.Fill;
        pondView.Location = new Point(0, 61);
        pondView.Margin = new Padding(0);
        pondView.Name = "pondView";
        pondView.Size = new Size(930, 470);
        pondView.TabIndex = 1;
        // 
        // preset
        // 
        preset.DropDownStyle = ComboBoxStyle.DropDownList;
        preset.Items.AddRange(new object[] { "Золоті рибки", "Кої та окуні", "Змішаний ставок" });
        preset.Location = new Point(131, 11);
        preset.Name = "preset";
        preset.Size = new Size(190, 31);
        preset.TabIndex = 1;
        preset.SelectedIndexChanged += PresetChanged;
        // 
        // pause
        // 
        pause.AutoSize = true;
        pause.Location = new Point(327, 11);
        pause.Name = "pause";
        pause.Size = new Size(75, 33);
        pause.TabIndex = 2;
        pause.Text = "Пауза";
        pause.Click += ToggleAnimation;
        // 
        // counts
        // 
        counts.AutoSize = true;
        counts.Location = new Point(3, 531);
        counts.Name = "counts";
        counts.Padding = new Padding(12, 8, 12, 8);
        counts.Size = new Size(24, 39);
        counts.TabIndex = 2;
        // 
        // presetLabel
        // 
        presetLabel.AutoSize = true;
        presetLabel.Location = new Point(12, 15);
        presetLabel.Margin = new Padding(0, 7, 8, 0);
        presetLabel.Name = "presetLabel";
        presetLabel.Size = new Size(108, 23);
        presetLabel.TabIndex = 0;
        presetLabel.Text = "Набір рибок";
        // 
        // toolbar
        // 
        toolbar.AutoSize = true;
        toolbar.Controls.Add(presetLabel);
        toolbar.Controls.Add(preset);
        toolbar.Controls.Add(pause);
        toolbar.Dock = DockStyle.Fill;
        toolbar.Location = new Point(3, 3);
        toolbar.Name = "toolbar";
        toolbar.Padding = new Padding(12, 8, 12, 8);
        toolbar.Size = new Size(924, 55);
        toolbar.TabIndex = 0;
        // 
        // layout
        // 
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(pondView, 0, 1);
        layout.Controls.Add(counts, 0, 2);
        layout.Dock = DockStyle.Fill;
        layout.Location = new Point(0, 0);
        layout.Name = "layout";
        layout.RowCount = 3;
        layout.RowStyles.Add(new RowStyle());
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle());
        layout.Size = new Size(930, 570);
        layout.TabIndex = 0;
        // 
        // animation
        // 
        animation.Interval = 16;
        animation.Tick += Animate;
        // 
        // PondForm
        // 
        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(930, 570);
        Controls.Add(layout);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(550, 340);
        Name = "PondForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Ставок із рибками ";
        Load += PondForm_Load;
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        layout.ResumeLayout(false);
        layout.PerformLayout();
        ResumeLayout(false);
    }
}
