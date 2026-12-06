namespace HouseLibrary;

public sealed class House
{
    public string Name { get; }
    public string Foundation { get; internal set; } = "";
    public string Walls { get; internal set; } = "";
    public string Roof { get; internal set; } = "";
    public string Windows { get; internal set; } = "";
    public string Utilities { get; internal set; } = "";
    public string Finish { get; internal set; } = "";

    internal House(string name)
    {
        Name = name;
    }
}
