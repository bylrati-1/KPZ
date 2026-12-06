namespace HouseLibrary;

public interface IHouseBuilder
{
    string BuildFoundation();
    string BuildWalls();
    string BuildRoof();
    string InstallWindows();
    string InstallUtilities();
    string FinishHouse();
    House GetResult();
}
