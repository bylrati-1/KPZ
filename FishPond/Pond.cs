using System.Drawing;

namespace FishPond;

sealed class Pond
{
    public const int Width = 900;
    public const int Height = 460;

    private readonly FishTypeFactory factory = new();
    private readonly List<Fish> fish = new();
    public int FishCount => fish.Count;
    public int ActiveTypeCount { get; private set; }
    public int CachedTypeCount => factory.CachedCount;

    public void Load(params (FishKind Kind, int Count)[] groups)
    {
        fish.Clear();
        foreach (var (kind, count) in groups)
        {
            var type = factory.GetType(kind);
            for (int index = 0; index < count; index++)
            {
                float direction = Random.Shared.Next(2) == 0 ? -1 : 1;
                fish.Add(new Fish(type,
                    Random.Shared.Next(60, Width - 60),
                    Random.Shared.Next(40, Height - 40),
                    direction * Random.Shared.Next(25, 95),
                    Random.Shared.Next(-30, 31)));
            }
        }
        ActiveTypeCount = fish.Select(item => item.Type).Distinct().Count();
    }

    public void Advance(float seconds)
    {
        foreach (var item in fish)
            item.Advance(seconds, Width, Height);
    }

    public void Draw(Graphics graphics)
    {
        using var brush = new SolidBrush(Color.White);
        foreach (var item in fish)
            item.Draw(graphics, brush);
    }
}
