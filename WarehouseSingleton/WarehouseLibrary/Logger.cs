namespace WarehouseLibrary;

public sealed class Logger
{
    public static Logger Instance { get; } = new Logger();

    private readonly DocumentSaver _documentSaver;

    private Logger()
    {
        _documentSaver = DocumentSaver.Instance;
    }

    public void Write(string message)
    {
        string line = message.Replace('\r', ' ').Replace('\n', ' ');
        _documentSaver.AppendLog($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {line}");
    }
}
