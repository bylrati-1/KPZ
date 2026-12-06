namespace HouseLibrary;

public sealed class ConstructionDirector
{
    public const int TotalSteps = 6;

    private readonly IHouseBuilder _builder;
    public int CompletedSteps { get; private set; }

    public ConstructionDirector(IHouseBuilder builder)
    {
        _builder = builder ?? throw new ArgumentNullException(nameof(builder));
    }

    public (string Name, string Detail) BuildNextStep()
    {
        var step = CompletedSteps switch
        {
            0 => ("Фундамент", _builder.BuildFoundation()),
            1 => ("Стіни", _builder.BuildWalls()),
            2 => ("Дах", _builder.BuildRoof()),
            3 => ("Вікна", _builder.InstallWindows()),
            4 => ("Комунікації", _builder.InstallUtilities()),
            5 => ("Оздоблення", _builder.FinishHouse()),
            _ => throw new InvalidOperationException("Будівництво вже завершено.")
        };

        CompletedSteps++;
        return step;
    }

    public House GetResult()
    {
        if (CompletedSteps != TotalSteps)
        {
            throw new InvalidOperationException("Спочатку виконайте всі етапи будівництва.");
        }

        return _builder.GetResult();
    }
}
