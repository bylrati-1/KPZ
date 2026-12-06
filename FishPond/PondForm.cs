using System.Diagnostics;

namespace FishPond;

sealed partial class PondForm : Form
{
    private readonly Pond pond = new();
    private readonly Stopwatch clock = new();

    public PondForm()
    {
        InitializeComponent();
        pondView.Model = pond;
        preset.SelectedIndex = 0;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        clock.Restart();
        animation.Start();
    }

    private void PresetChanged(object? sender, EventArgs e)
    {
        switch (preset.SelectedIndex)
        {
            case 0:
                pond.Load((FishKind.Goldfish, 20));
                break;
            case 1:
                pond.Load((FishKind.Koi, 12), (FishKind.Perch, 18));
                break;
            case 2:
                pond.Load((FishKind.Goldfish, 18), (FishKind.Koi, 12),
                    (FishKind.Perch, 20), (FishKind.Guppy, 30));
                break;
        }

        counts.Text = $"Рибок: {pond.FishCount}   Видів у ставку: {pond.ActiveTypeCount}   Спільних об’єктів у кеші: {pond.CachedTypeCount}";
        pondView.Invalidate();
    }

    private void ToggleAnimation(object? sender, EventArgs e)
    {
        animation.Enabled = !animation.Enabled;
        pause.Text = animation.Enabled ? "Пауза" : "Продовжити";
        if (animation.Enabled)
            clock.Restart();
    }

    private void Animate(object? sender, EventArgs e)
    {
        float seconds = Math.Min((float)clock.Elapsed.TotalSeconds, 0.08F);
        clock.Restart();
        pond.Advance(seconds);
        pondView.Invalidate();
    }

    private void PondForm_Load(object sender, EventArgs e)
    {

    }
}
