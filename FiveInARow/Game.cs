namespace FiveInARow;

enum Stone { Empty, Black, White }

enum MoveResult { Placed, Won, Draw, Occupied, OutsideBoard, GameFinished, Blocked }

interface IGame
{
    int Size { get; }
    Stone CurrentPlayer { get; }
    Stone Winner { get; }
    bool IsFinished { get; }
    Stone GetStone(int row, int column);
    MoveResult Play(int row, int column);
    void Reset();
}

sealed class FiveInARowGame : IGame
{
    internal const int BoardSize = 15;
    private const int WinningLength = 5;
    private static readonly (int Row, int Column)[] Directions = [(0, 1), (1, 0), (1, 1), (1, -1)];
    private readonly Stone[,] board = new Stone[BoardSize, BoardSize];
    private int moves;

    public int Size => BoardSize;
    public Stone CurrentPlayer { get; private set; } = Stone.Black;
    public Stone Winner { get; private set; }
    public bool IsFinished => Winner != Stone.Empty || moves == Size * Size;

    public Stone GetStone(int row, int column) => board[row, column];

    public MoveResult Play(int row, int column)
    {
        if (IsFinished)
            return MoveResult.GameFinished;
        if (!OnBoard(row, column))
            return MoveResult.OutsideBoard;
        if (board[row, column] != Stone.Empty)
            return MoveResult.Occupied;

        board[row, column] = CurrentPlayer;
        moves++;
        foreach (var (stepRow, stepColumn) in Directions)
        {
            int length = 1 + Count(row, column, stepRow, stepColumn)
                + Count(row, column, -stepRow, -stepColumn);
            if (length >= WinningLength)
            {
                Winner = CurrentPlayer;
                return MoveResult.Won;
            }
        }

        if (IsFinished)
            return MoveResult.Draw;

        CurrentPlayer = CurrentPlayer == Stone.Black ? Stone.White : Stone.Black;
        return MoveResult.Placed;
    }

    public void Reset()
    {
        Array.Clear(board);
        moves = 0;
        CurrentPlayer = Stone.Black;
        Winner = Stone.Empty;
    }

    internal static bool OnBoard(int row, int column) => row >= 0 && row < BoardSize && column >= 0 && column < BoardSize;

    private int Count(int row, int column, int stepRow, int stepColumn)
    {
        int count = 0;
        row += stepRow;
        column += stepColumn;
        while (OnBoard(row, column) && board[row, column] == CurrentPlayer)
        {
            count++;
            row += stepRow;
            column += stepColumn;
        }
        return count;
    }
}

sealed class GameProxy : IGame
{
    private FiveInARowGame? realGame;

    public bool MovesLocked { get; private set; }
    public bool IsGameCreated => realGame is not null;
    public int Size => FiveInARowGame.BoardSize;
    public Stone CurrentPlayer => realGame?.CurrentPlayer ?? Stone.Black;
    public Stone Winner => realGame?.Winner ?? Stone.Empty;
    public bool IsFinished => realGame?.IsFinished ?? false;

    public Stone GetStone(int row, int column)
    {
        if (!FiveInARowGame.OnBoard(row, column))
            throw new IndexOutOfRangeException();

        return realGame?.GetStone(row, column) ?? Stone.Empty;
    }

    public void SetMovesLocked(bool locked) => MovesLocked = locked;

    public MoveResult Play(int row, int column)
    {
        if (MovesLocked)
            return MoveResult.Blocked;

        if (realGame is null)
        {
            if (!FiveInARowGame.OnBoard(row, column))
                return MoveResult.OutsideBoard;

            realGame = new FiveInARowGame();
        }

        return realGame.Play(row, column);
    }

    public void Reset() => realGame?.Reset();
}
