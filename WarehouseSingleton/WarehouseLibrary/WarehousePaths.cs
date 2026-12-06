namespace WarehouseLibrary;

internal static class WarehousePaths
{
    internal static string DataDirectory
    {
        get
        {
            for (DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);
                 directory != null;
                 directory = directory.Parent)
            {
                if (File.Exists(Path.Combine(directory.FullName, "WarehouseSingleton.sln")))
                {
                    return Path.Combine(directory.FullName, "Data");
                }
            }

            return Path.Combine(AppContext.BaseDirectory, "Data");
        }
    }
}
