namespace TextFormatAdapter;

sealed partial class ConverterForm : Form
{
    private readonly TextConverter converter;
    private string? inputPath;

    public ConverterForm() : this(new TextConverter())
    {
    }

    public ConverterForm(TextConverter converter)
    {
        this.converter = converter;
        InitializeComponent();

        foreach (var format in converter.Formats)
            output.Items.Add($"{format.Name} ({format.Extension})");
        output.SelectedIndex = 2;
    }

    private void OpenButton_Click(object? sender, EventArgs e) => OpenFile();

    private void SaveButton_Click(object? sender, EventArgs e) => SaveFile();

    private void OpenFile()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Підтримувані формати|*.docx;*.xlsx;*.txt|Word|*.docx|Excel|*.xlsx|Звичайний текст|*.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        RunFileOperation(() =>
        {
            editor.Text = converter.Read(dialog.FileName);
            inputPath = dialog.FileName;
            status.Text = $"Відкрито: {Path.GetFileName(dialog.FileName)}";
        });
    }

    private void SaveFile()
    {
        var format = converter.Formats[output.SelectedIndex];
        using var dialog = new SaveFileDialog
        {
            Filter = $"{format.Name}|*{format.Extension}",
            DefaultExt = format.Extension.TrimStart('.'),
            FileName = inputPath is null ? "Текст" : Path.GetFileNameWithoutExtension(inputPath)
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        if (!Path.GetExtension(dialog.FileName).Equals(format.Extension, StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, $"Для вибраного формату потрібне розширення {format.Extension}.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        RunFileOperation(() =>
        {
            converter.Write(dialog.FileName, editor.Text);
            status.Text = $"Збережено: {Path.GetFileName(dialog.FileName)}";
        });
    }

    private void RunFileOperation(Action operation)
    {
        try
        {
            operation();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException
            or NotSupportedException or InvalidDataException or System.Text.DecoderFallbackException
            or DocumentFormat.OpenXml.Packaging.OpenXmlPackageException or System.Xml.XmlException
            or ArgumentException or FormatException)
        {
            MessageBox.Show(this, error.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
