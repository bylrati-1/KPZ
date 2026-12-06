using System.Drawing;
using System.Drawing.Drawing2D;

namespace FiveInARow;

sealed class BoardView : Control
{
    public BoardView()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.FromArgb(239, 211, 164);
        MinimumSize = new Size(250, 250);
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal IGame? Game { get; set; }

    internal bool TryGetCell(Point location, out int row, out int column)
    {
        row = column = -1;
        if (Game is null)
            return false;

        var (left, top, step) = BoardGeometry(Game.Size);
        row = (int)Math.Round((location.Y - top) / step);
        column = (int)Math.Round((location.X - left) / step);
        return row >= 0 && row < Game.Size && column >= 0 && column < Game.Size;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        const int DefaultSize = 15;
        int size = Game?.Size ?? DefaultSize;
        var (left, top, step) = BoardGeometry(size);
        float span = step * (size - 1);

        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var grid = new Pen(Color.FromArgb(122, 83, 46));
        for (int index = 0; index < size; index++)
        {
            float offset = index * step;
            graphics.DrawLine(grid, left, top + offset, left + span, top + offset);
            graphics.DrawLine(grid, left + offset, top, left + offset, top + span);
        }

        float radius = step * 0.38F;
        for (int row = 0; row < size; row++)
        {
            for (int column = 0; column < size; column++)
            {
                var stone = Game?.GetStone(row, column) ?? Stone.Empty;
                if (stone == Stone.Empty)
                    continue;

                var bounds = new RectangleF(left + column * step - radius, top + row * step - radius, radius * 2, radius * 2);
                graphics.FillEllipse(stone == Stone.Black ? Brushes.Black : Brushes.WhiteSmoke, bounds);
                graphics.DrawEllipse(Pens.DimGray, bounds);
            }
        }
    }

    private (float Left, float Top, float Step) BoardGeometry(int size)
    {
        float span = Math.Max(1, Math.Min(ClientSize.Width, ClientSize.Height) - 40);
        return ((ClientSize.Width - span) / 2, (ClientSize.Height - span) / 2, span / (size - 1));
    }
}
