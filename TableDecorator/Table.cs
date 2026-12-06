namespace TableDecoratorApp;

interface ITable
{
    TableData Render();
}

sealed class TableData
{
    public IReadOnlyList<string> Columns { get; }
    public IReadOnlyList<IReadOnlyList<string>> Rows { get; }

    public TableData(IEnumerable<string> columns, IEnumerable<IEnumerable<string>> rows)
    {
        Columns = Array.AsReadOnly(columns.ToArray());
        if (Columns.Count == 0)
            throw new ArgumentException("Таблиця має містити хоча б один стовпець.", nameof(columns));

        var snapshot = new List<IReadOnlyList<string>>();
        foreach (var row in rows)
        {
            var cells = row.ToArray();
            if (cells.Length != Columns.Count)
                throw new ArgumentException("Кожен рядок має містити стільки клітинок, скільки є стовпців.", nameof(rows));
            snapshot.Add(Array.AsReadOnly(cells));
        }
        Rows = snapshot.AsReadOnly();
    }
}

sealed class Table(TableData data) : ITable
{
    public TableData Render() => data;
}
