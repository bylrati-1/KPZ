using System.Drawing;
using System.Drawing.Drawing2D;

namespace FishPond;

sealed class PondView : Panel
{
    public PondView()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.FromArgb(9, 41, 59);
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Pond? Model { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (ClientSize.Width == 0 || ClientSize.Height == 0)
            return;

        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var water = new LinearGradientBrush(ClientRectangle, Color.FromArgb(24, 129, 153),
            Color.FromArgb(8, 49, 79), LinearGradientMode.Vertical);
        graphics.FillRectangle(water, ClientRectangle);

        var transform = graphics.Save();
        float scale = Math.Min(ClientSize.Width / (float)Pond.Width, ClientSize.Height / (float)Pond.Height);
        graphics.TranslateTransform((ClientSize.Width - Pond.Width * scale) / 2,
            (ClientSize.Height - Pond.Height * scale) / 2);
        graphics.ScaleTransform(scale, scale);

        using var ripple = new Pen(Color.FromArgb(36, 214, 249, 255));
        for (int index = 0; index < 7; index++)
            graphics.DrawEllipse(ripple, 65 + index * 118, 49 + index % 3 * 124, 80, 17);

        Model?.Draw(graphics);
        graphics.Restore(transform);
    }
}
