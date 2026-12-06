using System.Text;
using WarehouseLibrary;

namespace WarehouseApp;

public partial class DocumentsForm : Form
{
    private readonly dbManager _dbManager = dbManager.Instance;
    private readonly DocumentSaver _documentSaver = DocumentSaver.Instance;
    private readonly Logger _logger = Logger.Instance;

    public DocumentsForm()
    {
        InitializeComponent();
    }

    private void DocumentsForm_Shown(object? sender, EventArgs e)
    {
        RunAction("Відкрито форму «Документи і журнал»", LoadLog);
    }

    private void DocumentsForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        RunAction("Закрито форму «Документи і журнал»");
    }

    private void RefreshButton_Click(object? sender, EventArgs e)
    {
        RunAction("Натиснуто «Оновити журнал»", LoadLog);
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        RunAction("Натиснуто «Зберегти звіт»", () =>
        {
            var report = new StringBuilder();
            report.AppendLine("Звіт про залишки товарів");
            report.AppendLine($"{DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            report.AppendLine();
            foreach (Product product in _dbManager.GetProducts())
            {
                report.AppendLine($"{product.Id}. {product.Name} — {product.Quantity} од.");
            }

            string fileName = $"Залишки-{DateTime.Now:yyyyMMdd-HHmmss-fffffff}.txt";
            string path = _documentSaver.SaveDocument(fileName, report.ToString());
            savedPath.Text = path;
            _logger.Write($"Збережено звіт «{fileName}»");
            LoadLog();
        });
    }

    private void LoadLog()
    {
        logTextBox.Text = _documentSaver.ReadLog();
        logTextBox.SelectionStart = logTextBox.TextLength;
        logTextBox.ScrollToCaret();
    }

    private void RunAction(string description, Action? action = null)
    {
        FormActions.Run(this, _logger, description, action);
    }

    private void DocumentsForm_Load(object sender, EventArgs e)
    {

    }
}
