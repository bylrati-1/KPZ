using WarehouseLibrary;

namespace WarehouseApp;

public partial class ProductsForm : Form
{
    private readonly dbManager _dbManager = dbManager.Instance;
    private readonly Logger _logger = Logger.Instance;
    private bool _loading;

    public ProductsForm()
    {
        InitializeComponent();
    }

    private void ProductsForm_Shown(object? sender, EventArgs e)
    {
        RunAction("Відкрито форму «Товари»", () =>
        {
            if (!_dbManager.IsConfigured)
            {
                using var form = new ConnectionForm();
                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    Close();
                    return;
                }
            }

            LoadProducts();
        });
    }

    private void ProductsForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        RunAction("Закрито форму «Товари»");
    }

    private void ReloadButton_Click(object? sender, EventArgs e)
    {
        RunAction("Натиснуто «Оновити» на формі товарів", LoadProducts);
    }

    private void ReceiveButton_Click(object? sender, EventArgs e)
    {
        RunAction("Натиснуто «Надходження»", () => ChangeStock(true));
    }

    private void IssueButton_Click(object? sender, EventArgs e)
    {
        RunAction("Натиснуто «Видача»", () => ChangeStock(false));
    }

    private void DocumentsButton_Click(object? sender, EventArgs e)
    {
        RunAction("Натиснуто «Документи і журнал»", () =>
        {
            using var form = new DocumentsForm();
            form.ShowDialog(this);
        });
    }

    private void ProductsGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_loading && productsGrid.CurrentRow?.DataBoundItem is Product product)
        {
            RunAction($"Вибрано товар №{product.Id} «{product.Name}»");
        }
    }

    private void QuantityInput_ValueChanged(object? sender, EventArgs e)
    {
        RunAction($"Змінено кількість на {quantityInput.Value:0}");
    }

    private void ChangeStock(bool isReceipt)
    {
        if (productsGrid.CurrentRow?.DataBoundItem is not Product product)
        {
            throw new InvalidOperationException("Виберіть товар у таблиці.");
        }

        int quantity = (int)quantityInput.Value;
        if (isReceipt)
        {
            _dbManager.ReceiveStock(product.Id, quantity);
        }
        else
        {
            _dbManager.IssueStock(product.Id, quantity);
        }

        LoadProducts();
    }

    private void LoadProducts()
    {
        int? selectedId = (productsGrid.CurrentRow?.DataBoundItem as Product)?.Id;
        _loading = true;
        try
        {
            productsGrid.DataSource = _dbManager.GetProducts();
            foreach (DataGridViewRow row in productsGrid.Rows)
            {
                if (row.DataBoundItem is Product product && product.Id == selectedId)
                {
                    productsGrid.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }
        finally
        {
            _loading = false;
        }
    }

    private void RunAction(string description, Action? action = null)
    {
        FormActions.Run(this, _logger, description, action);
    }
}
