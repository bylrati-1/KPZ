using WarehouseLibrary;

namespace WarehouseApp;

public partial class ConnectionForm : Form
{
    private readonly dbManager _dbManager = dbManager.Instance;
    private readonly Logger _logger = Logger.Instance;

    public ConnectionForm()
    {
        InitializeComponent();
    }

    private void ConnectButton_Click(object? sender, EventArgs e)
    {
        FormActions.Run(this, _logger, "Натиснуто «Підключитися»", () =>
        {
            _dbManager.Connect(hostInput.Text.Trim(), (uint)portInput.Value,
                userInput.Text.Trim(), passwordInput.Text);
            passwordInput.Clear();
            DialogResult = DialogResult.OK;
        });
    }

    private void ConnectionForm_Shown(object? sender, EventArgs e)
    {
        FormActions.Run(this, _logger, "Відкрито форму підключення до MySQL", null);
        passwordInput.Focus();
    }

    private void ConnectionForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        FormActions.Run(this, _logger, "Закрито форму підключення до MySQL", null);
    }

    private void ConnectionForm_Load(object sender, EventArgs e)
    {

    }
}
