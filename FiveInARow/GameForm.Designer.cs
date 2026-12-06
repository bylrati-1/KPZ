#nullable disable

namespace FiveInARow;

partial class GameForm
{
    private BoardView board;
    private CheckBox lockMoves;
    private Button newGame;
    private Label status;
    private Label proxyStatus;
    private FlowLayoutPanel toolbar;
    private TableLayoutPanel layout;

    private void InitializeComponent()
    {
        board = new BoardView();
        lockMoves = new CheckBox();
        newGame = new Button();
        status = new Label();
        proxyStatus = new Label();
        toolbar = new FlowLayoutPanel();
        layout = new TableLayoutPanel();
        toolbar.SuspendLayout();
        layout.SuspendLayout();
        SuspendLayout();
        // 
        // board
        // 
        board.BackColor = Color.FromArgb(239, 211, 164);
        board.Dock = DockStyle.Fill;
        board.Location = new Point(12, 61);
        board.Margin = new Padding(12, 0, 12, 0);
        board.MinimumSize = new Size(250, 250);
        board.Name = "board";
        board.Size = new Size(636, 591);
        board.TabIndex = 1;
        board.MouseClick += BoardClicked;
        // 
        // lockMoves
        // 
        lockMoves.AutoSize = true;
        lockMoves.Location = new Point(123, 15);
        lockMoves.Margin = new Padding(14, 7, 4, 0);
        lockMoves.Name = "lockMoves";
        lockMoves.Size = new Size(172, 27);
        lockMoves.TabIndex = 1;
        lockMoves.Text = "Заблокувати ходи";
        lockMoves.CheckedChanged += LockChanged;
        // 
        // newGame
        // 
        newGame.AutoSize = true;
        newGame.Location = new Point(15, 11);
        newGame.Name = "newGame";
        newGame.Size = new Size(91, 33);
        newGame.TabIndex = 0;
        newGame.Text = "Нова гра";
        newGame.Click += NewGame;
        // 
        // status
        // 
        status.Dock = DockStyle.Fill;
        status.Location = new Point(3, 652);
        status.Name = "status";
        status.Padding = new Padding(12, 0, 12, 0);
        status.Size = new Size(654, 48);
        status.TabIndex = 2;
        status.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // proxyStatus
        // 
        proxyStatus.AutoSize = true;
        proxyStatus.Location = new Point(313, 16);
        proxyStatus.Margin = new Padding(14, 8, 4, 0);
        proxyStatus.Name = "proxyStatus";
        proxyStatus.Size = new Size(222, 23);
        proxyStatus.TabIndex = 2;
        proxyStatus.Text = "Об’єкт гри ще не створено";
        // 
        // toolbar
        // 
        toolbar.AutoSize = true;
        toolbar.Controls.Add(newGame);
        toolbar.Controls.Add(lockMoves);
        toolbar.Controls.Add(proxyStatus);
        toolbar.Dock = DockStyle.Fill;
        toolbar.Location = new Point(3, 3);
        toolbar.Name = "toolbar";
        toolbar.Padding = new Padding(12, 8, 12, 8);
        toolbar.Size = new Size(654, 55);
        toolbar.TabIndex = 0;
        // 
        // layout
        // 
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(board, 0, 1);
        layout.Controls.Add(status, 0, 2);
        layout.Dock = DockStyle.Fill;
        layout.Location = new Point(0, 0);
        layout.Name = "layout";
        layout.RowCount = 3;
        layout.RowStyles.Add(new RowStyle());
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        layout.Size = new Size(660, 700);
        layout.TabIndex = 0;
        // 
        // GameForm
        // 
        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(660, 700);
        Controls.Add(layout);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(420, 460);
        Name = "GameForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "П’ять у рядку  ";
        Load += GameForm_Load;
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        layout.ResumeLayout(false);
        layout.PerformLayout();
        ResumeLayout(false);
    }
}
