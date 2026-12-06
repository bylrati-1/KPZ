namespace TextFormatAdapter;

sealed class TextConverter
{
    private readonly ITextAdapter[] adapters =
    [
        new WordAdapter(new WordFile()),
        new ExcelAdapter(new ExcelFile()),
        new PlainTextAdapter(new PlainTextFile())
    ];

    public IReadOnlyList<ITextAdapter> Formats => adapters;

    public string Read(string path) => FindAdapter(path).ReadText(path);

    public void Write(string path, string text)
    {
        var adapter = FindAdapter(path);
        var target = Path.GetFullPath(path);
        var temporary = Path.Combine(Path.GetDirectoryName(target)!, Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            adapter.WriteText(temporary, text);
            File.Move(temporary, target, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    private ITextAdapter FindAdapter(string path) =>
        adapters.FirstOrDefault(adapter => string.Equals(adapter.Extension, Path.GetExtension(path), StringComparison.OrdinalIgnoreCase))
        ?? throw new NotSupportedException("Підтримуються лише файли .docx, .xlsx і .txt.");
}

interface ITextAdapter
{
    string Extension { get; }
    string Name { get; }
    string ReadText(string path);
    void WriteText(string path, string text);
}

sealed class WordAdapter(WordFile file) : ITextAdapter
{
    public string Extension => ".docx";
    public string Name => "Word";
    public string ReadText(string path) => string.Join(Environment.NewLine, file.ReadParagraphs(path));
    public void WriteText(string path, string text) => file.WriteParagraphs(path, TextLines.Split(text));
}

sealed class ExcelAdapter(ExcelFile file) : ITextAdapter
{
    public string Extension => ".xlsx";
    public string Name => "Excel";
    public string ReadText(string path) => string.Join(Environment.NewLine, file.ReadRows(path).Select(row => string.Join("\t", row)));
    public void WriteText(string path, string text) => file.WriteRows(path, TextLines.Split(text).Select(line => line.Split('\t')));
}

sealed class PlainTextAdapter(PlainTextFile file) : ITextAdapter
{
    public string Extension => ".txt";
    public string Name => "Звичайний текст";
    public string ReadText(string path) => file.ReadFile(path);
    public void WriteText(string path, string text) => file.WriteFile(path, text);
}

static class TextLines
{
    public static string[] Split(string text) => text.ReplaceLineEndings("\n").Split('\n');
}
