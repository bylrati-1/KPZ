namespace TableDecoratorApp;

abstract class TableDecorator(ITable wrapped) : ITable
{
    protected ITable Wrapped { get; } = wrapped;

    public virtual TableData Render() => Wrapped.Render();
}

sealed class ConsoleTableDecorator(ITable wrapped, TextWriter output) : TableDecorator(wrapped)
{
    public override TableData Render()
    {
        var data = base.Render();
        var widths = data.Columns.Select(text => SingleLine(text).Length).ToArray();
        foreach (var row in data.Rows)
        {
            for (int index = 0; index < widths.Length; index++)
                widths[index] = Math.Max(widths[index], SingleLine(row[index]).Length);
        }

        var border = "+" + string.Join("+", widths.Select(width => new string('-', width + 2))) + "+";
        output.WriteLine(border);
        WriteRow(data.Columns, widths);
        output.WriteLine(border);
        foreach (var row in data.Rows)
            WriteRow(row, widths);
        output.WriteLine(border);
        return data;
    }

    private void WriteRow(IReadOnlyList<string> row, int[] widths)
    {
        var cells = row.Select((text, index) => SingleLine(text).PadRight(widths[index]));
        output.WriteLine("| " + string.Join(" | ", cells) + " |");
    }

    private static string SingleLine(string text) => text.ReplaceLineEndings(" ").Replace('\t', ' ');
}

sealed class GridTableDecorator(ITable wrapped, DataGridView grid) : TableDecorator(wrapped)
{
    public override TableData Render()
    {
        var data = base.Render();
        grid.SuspendLayout();
        try
        {
            grid.Rows.Clear();
            grid.Columns.Clear();
            for (int index = 0; index < data.Columns.Count; index++)
                grid.Columns.Add($"Column{index}", data.Columns[index]);

            foreach (var row in data.Rows)
                grid.Rows.Add(row.Cast<object>().ToArray());
        }
        finally
        {
            grid.ResumeLayout();
        }
        return data;
    }
}
