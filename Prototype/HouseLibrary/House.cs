namespace HouseLibrary;

public sealed class House : IHousePrototype
{
    public string Name { get; }
    public string Foundation { get; internal set; } = "";
    public string Walls { get; internal set; } = "";
    public string Roof { get; internal set; } = "";
    public string Windows { get; internal set; } = "";
    public string Utilities { get; internal set; } = "";
    public string Finish { get; internal set; } = "";
    public string Address { get; set; } = "";

    internal House(string name)
    {
        Name = name;
    }

    private House(House source)
    {
        Name = source.Name;
        Foundation = source.Foundation;
        Walls = source.Walls;
        Roof = source.Roof;
        Windows = source.Windows;
        Utilities = source.Utilities;
        Finish = source.Finish;
        Address = source.Address;
    }

    public House Clone()
    {
        return new House(this);
    }
}
