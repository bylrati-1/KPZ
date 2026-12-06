#nullable disable

namespace TableDecoratorApp;

partial class TableForm
{
    private DataGridView grid;
    private ComboBox displayMode;
    private Button showButton;
    private Label modeLabel;
    private Label status;
    private FlowLayoutPanel toolbar;
    private TableLayoutPanel layout;

    private void InitializeComponent()
    {
        grid = new DataGridView();
        displayMode = new ComboBox();
        showButton = new Button();
        modeLabel = new Label();
        status = new Label();
        toolbar = new FlowLayoutPanel();
        layout = new TableLayoutPanel();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        toolbar.SuspendLayout();
        layout.SuspendLayout();
        SuspendLayout();
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = SystemColors.Window;
        grid.ColumnHeadersHeight = 29;
        grid.Dock = DockStyle.Fill;
        grid.Location = new Point(12, 61);
        grid.Margin = new Padding(12, 0, 12, 0);
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowHeadersWidth = 51;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(696, 265);
        grid.TabIndex = 1;
        // 
        // displayMode
        // 
        displayMode.DropDownStyle = ComboBoxStyle.DropDownList;
        displayMode.Items.AddRange(new object[] { "Консоль", "Вікно", "Консоль і вікно" });
        displayMode.Location = new Point(118, 11);
        displayMode.Name = "displayMode";
        displayMode.Size = new Size(180, 31);
        displayMode.TabIndex = 1;
        // 
        // showButton
        // 
        showButton.AutoSize = true;
        showButton.Location = new Point(304, 11);
        showButton.Name = "showButton";
        showButton.Size = new Size(167, 33);
        showButton.TabIndex = 2;
        showButton.Text = "Показати таблицю";
        showButton.Click += ShowTable;
        // 
        // modeLabel
        // 
        modeLabel.AutoSize = true;
        modeLabel.Location = new Point(12, 15);
        modeLabel.Margin = new Padding(0, 7, 8, 0);
        modeLabel.Name = "modeLabel";
        modeLabel.Size = new Size(95, 23);
        modeLabel.TabIndex = 0;
        modeLabel.Text = "Виведення";
        // 
        // status
        // 
        status.AutoSize = true;
        status.Location = new Point(3, 326);
        status.Name = "status";
        status.Padding = new Padding(12, 8, 12, 8);
        status.Size = new Size(251, 39);
        status.TabIndex = 2;
        status.Text = "Виберіть спосіб виведення.";
        // 
        // toolbar
        // 
        toolbar.AutoSize = true;
        toolbar.Controls.Add(modeLabel);
        toolbar.Controls.Add(displayMode);
        toolbar.Controls.Add(showButton);
        toolbar.Dock = DockStyle.Fill;
        toolbar.Location = new Point(3, 3);
        toolbar.Name = "toolbar";
        toolbar.Padding = new Padding(12, 8, 12, 8);
        toolbar.Size = new Size(714, 55);
        toolbar.TabIndex = 0;
        // 
        // layout
        // 
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(grid, 0, 1);
        layout.Controls.Add(status, 0, 2);
        layout.Dock = DockStyle.Fill;
        layout.Location = new Point(0, 0);
        layout.Name = "layout";
        layout.RowCount = 3;
        layout.RowStyles.Add(new RowStyle());
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle());
        layout.Size = new Size(720, 365);
        layout.TabIndex = 0;
        // 
        // TableForm
        // 
        AcceptButton = showButton;
        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(720, 365);
        Controls.Add(layout);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(490, 250);
        Name = "TableForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Декоратор";
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        layout.ResumeLayout(false);
        layout.PerformLayout();
        ResumeLayout(false);
    }
}
