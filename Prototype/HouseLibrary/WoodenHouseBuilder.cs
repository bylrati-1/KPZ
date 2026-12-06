namespace HouseLibrary;

public sealed class WoodenHouseBuilder : IHouseBuilder
{
    private readonly House _house = new House("Дерев’яний будинок");

    public string BuildFoundation() => _house.Foundation = "Пальовий фундамент";
    public string BuildWalls() => _house.Walls = "Стіни з дерев’яного бруса";
    public string BuildRoof() => _house.Roof = "Двосхилий дах з металочерепиці";
    public string InstallWindows() => _house.Windows = "Дерев’яні вікна зі склопакетом";
    public string InstallUtilities() => _house.Utilities = "Водопровід, електрика й електроконвектори";
    public string FinishHouse() => _house.Finish = "Обшивка дерев’яною вагонкою";
    public House GetResult() => _house;
}
