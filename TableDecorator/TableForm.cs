namespace TableDecoratorApp;

sealed partial class TableForm : Form
{
    private readonly ITable table = new Table(new TableData(
        ["Назва", "Вид", "Кількість"],
        [
            ["Золота рибка", "Декоративна", "20"],
            ["Кої", "Декоративна", "12"],
            ["Окунь", "Прісноводна", "18"]
        ]));

    public TableForm()
    {
        InitializeComponent();
        displayMode.SelectedIndex = 2;
        new GridTableDecorator(table, grid).Render();
    }

    private void ShowTable(object? sender, EventArgs e)
    {
        ITable decorated = table;
        bool toConsole = displayMode.SelectedIndex is 0 or 2;
        bool toWindow = displayMode.SelectedIndex is 1 or 2;

        if (toConsole)
            decorated = new ConsoleTableDecorator(decorated, Console.Out);
        if (toWindow)
            decorated = new GridTableDecorator(decorated, grid);
        else
        {
            grid.Rows.Clear();
            grid.Columns.Clear();
        }

        var data = decorated.Render();
        status.Text = displayMode.SelectedIndex switch
        {
            0 => $"Рядків: {data.Rows.Count}. Таблицю виведено в консоль.",
            1 => $"Рядків: {data.Rows.Count}. Таблицю показано у вікні.",
            _ => $"Рядків: {data.Rows.Count}. Таблицю показано у вікні й консолі."
        };
    }
}
