using System.Text;

namespace WarehouseLibrary;

public sealed class DocumentSaver
{
    public static DocumentSaver Instance { get; } = new DocumentSaver();

    private readonly string _directory;
    private readonly string _logPath;
    private readonly object _fileLock = new object();

    private DocumentSaver()
    {
        _directory = Path.Combine(WarehousePaths.DataDirectory, "Documents");
        _logPath = Path.Combine(_directory, "warehouse.log");
    }

    public string SaveDocument(string fileName, string content)
    {
        if (string.IsNullOrWhiteSpace(fileName) || fileName != Path.GetFileName(fileName)
            || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
            || !fileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Вкажіть ім’я текстового файлу з розширенням .txt.", nameof(fileName));
        }

        lock (_fileLock)
        {
            Directory.CreateDirectory(_directory);
            string path = Path.Combine(_directory, fileName);
            using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            using var writer = new StreamWriter(stream, Encoding.UTF8);
            writer.Write(content);
            return path;
        }
    }

    public void AppendLog(string entry)
    {
        lock (_fileLock)
        {
            Directory.CreateDirectory(_directory);
            File.AppendAllText(_logPath, entry + Environment.NewLine, Encoding.UTF8);
        }
    }

    public string ReadLog()
    {
        lock (_fileLock)
        {
            return File.Exists(_logPath) ? File.ReadAllText(_logPath, Encoding.UTF8) : "";
        }
    }
}
