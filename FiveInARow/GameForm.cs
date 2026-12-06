namespace FiveInARow;

sealed partial class GameForm : Form
{
    private readonly GameProxy proxy = new();
    private readonly IGame game;

    public GameForm()
    {
        game = proxy;
        InitializeComponent();
        board.Game = game;
        UpdateProxyStatus();
        status.Text = PlayerTurn();
    }

    private void BoardClicked(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || !board.TryGetCell(e.Location, out int row, out int column))
            return;

        var result = game.Play(row, column);
        UpdateProxyStatus();
        status.Text = result switch
        {
            MoveResult.Placed => PlayerTurn(),
            MoveResult.Won => game.Winner == Stone.Black ? "Чорні перемогли!" : "Білі перемогли!",
            MoveResult.Draw => "Нічия. Усі клітинки зайнято.",
            MoveResult.Occupied => $"Тут уже є камінь. {PlayerTurn()}",
            MoveResult.GameFinished => "Гру завершено. Натисніть «Нова гра».",
            MoveResult.Blocked => "Proxy відхилив хід. Зніміть блокування, щоб продовжити.",
            _ => "Виберіть перетин ліній на полі."
        };
        board.Invalidate();
    }

    private void LockChanged(object? sender, EventArgs e)
    {
        proxy.SetMovesLocked(lockMoves.Checked);
        status.Text = lockMoves.Checked ? "Ходи заблоковано. Спробуйте натиснути на поле."
            : game.IsFinished ? "Гру завершено. Натисніть «Нова гра»." : PlayerTurn();
    }

    private void NewGame(object? sender, EventArgs e)
    {
        game.Reset();
        status.Text = proxy.MovesLocked ? "Нова гра. Ходи залишаються заблокованими." : PlayerTurn();
        board.Invalidate();
    }

    private void UpdateProxyStatus() =>
        proxyStatus.Text = proxy.IsGameCreated ? "Об’єкт гри створено" : "Об’єкт гри ще не створено";

    private string PlayerTurn() => game.CurrentPlayer == Stone.Black ? "Хід чорних." : "Хід білих.";

    private void GameForm_Load(object sender, EventArgs e)
    {

    }
}
