namespace HouseLibrary;

public sealed class BrickHouseBuilder : IHouseBuilder
{
    private readonly House _house = new House("Цегляний будинок");

    public string BuildFoundation() => _house.Foundation = "Залізобетонний стрічковий фундамент";
    public string BuildWalls() => _house.Walls = "Стіни з керамічної цегли";
    public string BuildRoof() => _house.Roof = "Чотирисхилий дах з керамічної черепиці";
    public string InstallWindows() => _house.Windows = "Металопластикові вікна зі склопакетом";
    public string InstallUtilities() => _house.Utilities = "Водопровід, електрика й водяне опалення";
    public string FinishHouse() => _house.Finish = "Утеплення та декоративна штукатурка";
    public House GetResult() => _house;
}
