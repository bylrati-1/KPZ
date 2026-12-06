using System.Drawing;

namespace FishPond;

enum FishKind { Goldfish, Koi, Perch, Guppy }

sealed class FishType(Color bodyColor, Color finColor, float length, float height)
{
    public float Length { get; } = length;
    public float Height { get; } = height;

    private readonly PointF[] tail =
    [
        new(-length * 0.34F, 0),
        new(-length * 0.76F, -height * 0.48F),
        new(-length * 0.67F, 0),
        new(-length * 0.76F, height * 0.48F)
    ];

    public void Draw(Graphics graphics, SolidBrush brush, float x, float y, bool facingRight)
    {
        var transform = graphics.Save();
        graphics.TranslateTransform(x, y);
        if (!facingRight)
            graphics.ScaleTransform(-1, 1);

        brush.Color = finColor;
        graphics.FillPolygon(brush, tail);
        brush.Color = bodyColor;
        graphics.FillEllipse(brush, -Length / 2, -Height / 2, Length, Height);
        brush.Color = finColor;
        graphics.FillEllipse(brush, -Length * 0.17F, Height * 0.04F, Length * 0.24F, Height * 0.24F);
        graphics.FillEllipse(Brushes.White, Length * 0.23F, -Height * 0.27F, Height * 0.33F, Height * 0.33F);
        graphics.FillEllipse(Brushes.MidnightBlue, Length * 0.29F, -Height * 0.19F, Height * 0.17F, Height * 0.17F);
        graphics.Restore(transform);
    }
}

sealed class FishTypeFactory
{
    private readonly Dictionary<FishKind, FishType> types = new();

    public int CachedCount => types.Count;

    public FishType GetType(FishKind kind)
    {
        if (types.TryGetValue(kind, out var existing))
            return existing;

        var type = kind switch
        {
            FishKind.Goldfish => new FishType(Color.Gold, Color.OrangeRed, 34, 18),
            FishKind.Koi => new FishType(Color.Ivory, Color.Coral, 52, 22),
            FishKind.Perch => new FishType(Color.YellowGreen, Color.DarkOliveGreen, 42, 17),
            FishKind.Guppy => new FishType(Color.Turquoise, Color.MediumOrchid, 26, 12),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        types.Add(kind, type);
        return type;
    }
}

sealed class Fish(FishType type, float x, float y, float velocityX, float velocityY)
{
    public FishType Type { get; } = type;
    public float X { get; private set; } = x;
    public float Y { get; private set; } = y;
    private float VelocityX { get; set; } = velocityX;
    private float VelocityY { get; set; } = velocityY;

    public void Advance(float seconds, float width, float height)
    {
        X += VelocityX * seconds;
        Y += VelocityY * seconds;

        float marginX = Type.Length * 0.76F;
        float marginY = Type.Height / 2;
        if (X <= marginX || X >= width - marginX)
        {
            X = Math.Clamp(X, marginX, width - marginX);
            VelocityX = -VelocityX;
        }
        if (Y <= marginY || Y >= height - marginY)
        {
            Y = Math.Clamp(Y, marginY, height - marginY);
            VelocityY = -VelocityY;
        }
    }

    public void Draw(Graphics graphics, SolidBrush brush) => Type.Draw(graphics, brush, X, Y, VelocityX > 0);
}
