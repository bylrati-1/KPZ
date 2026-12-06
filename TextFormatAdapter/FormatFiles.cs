using System.Text;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using S = DocumentFormat.OpenXml.Spreadsheet;
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace TextFormatAdapter;

sealed class PlainTextFile
{
    public string ReadFile(string path) => File.ReadAllText(path, new UTF8Encoding(false, true));
    public void WriteFile(string path, string text) => File.WriteAllText(path, text, new UTF8Encoding(false));
}

sealed class WordFile
{
    public IEnumerable<string> ReadParagraphs(string path)
    {
        using var document = WordprocessingDocument.Open(path, false);
        var body = document.MainDocumentPart?.Document.Body
            ?? throw new InvalidDataException("У файлі Word відсутній основний документ.");
        foreach (var paragraph in body.Descendants<W.Paragraph>())
        {
            yield return string.Concat(paragraph.Descendants().Select(element => element switch
            {
                W.Text text => text.Text,
                W.TabChar => "\t",
                W.Break or W.CarriageReturn => Environment.NewLine,
                _ => ""
            }));
        }
    }

    public void WriteParagraphs(string path, IEnumerable<string> paragraphs)
    {
        using var document = WordprocessingDocument.Create(path, WordprocessingDocumentType.Document);
        var body = new W.Body();
        foreach (var paragraph in paragraphs)
        {
            var run = new W.Run();
            foreach (var (part, index) in paragraph.Split('\t').Select((part, index) => (part, index)))
            {
                if (index > 0)
                    run.Append(new W.TabChar());
                run.Append(new W.Text(part) { Space = SpaceProcessingModeValues.Preserve });
            }
            body.Append(new W.Paragraph(run));
        }
        var main = document.AddMainDocumentPart();
        main.Document = new W.Document(body);
        main.Document.Save();
    }
}

sealed class ExcelFile
{
    private const int MaximumRows = 1_048_576;
    private const int MaximumColumns = 16_384;
    private const int MaximumCellLength = 32_767;

    public IEnumerable<string[]> ReadRows(string path)
    {
        using var document = SpreadsheetDocument.Open(path, false);
        var workbook = document.WorkbookPart ?? throw new InvalidDataException("Відсутня книга Excel.");
        var sharedStrings = workbook.SharedStringTablePart?.SharedStringTable
            .Elements<S.SharedStringItem>().Select(item => item.InnerText).ToArray() ?? [];
        foreach (var sheet in workbook.Workbook.Sheets?.Elements<S.Sheet>() ?? [])
        {
            if (sheet.Id?.Value is not string id || workbook.GetPartById(id) is not WorksheetPart worksheet)
                continue;

            uint nextRow = 1;
            foreach (var row in worksheet.Worksheet.Descendants<S.Row>())
            {
                var rowNumber = row.RowIndex?.Value ?? nextRow;
                if (rowNumber < nextRow || rowNumber > MaximumRows)
                    throw new InvalidDataException("Некоректний номер рядка Excel.");
                while (nextRow < rowNumber)
                {
                    yield return [];
                    nextRow++;
                }

                var values = new List<string>();
                foreach (var cell in row.Elements<S.Cell>())
                {
                    int column = cell.CellReference?.Value is string reference ? ColumnIndex(reference) : values.Count;
                    if (column < values.Count || column >= MaximumColumns)
                        throw new InvalidDataException("Некоректна адреса клітинки Excel.");
                    while (values.Count < column)
                        values.Add("");
                    values.Add(ReadCell(cell, sharedStrings));
                }
                yield return values.ToArray();
                nextRow++;
            }
        }
    }

    public void WriteRows(string path, IEnumerable<string[]> rows)
    {
        using var document = SpreadsheetDocument.Create(path, SpreadsheetDocumentType.Workbook);
        var workbook = document.AddWorkbookPart();
        workbook.Workbook = new S.Workbook();
        var worksheet = workbook.AddNewPart<WorksheetPart>();
        var data = new S.SheetData();
        worksheet.Worksheet = new S.Worksheet(data);
        workbook.Workbook.AppendChild(new S.Sheets()).Append(new S.Sheet
        {
            Id = workbook.GetIdOfPart(worksheet),
            SheetId = 1,
            Name = "Текст"
        });

        uint rowNumber = 0;
        foreach (var values in rows)
        {
            rowNumber++;
            if (rowNumber > MaximumRows || values.Length > MaximumColumns)
                throw new InvalidDataException("Текст перевищує обмеження розміру аркуша Excel.");
            var row = new S.Row { RowIndex = rowNumber };
            foreach (var value in values)
            {
                if (value.Length > MaximumCellLength)
                    throw new InvalidDataException("Одна клітинка Excel може містити до 32 767 символів.");
                row.Append(new S.Cell
                {
                    DataType = S.CellValues.InlineString,
                    InlineString = new S.InlineString(new S.Text(value) { Space = SpaceProcessingModeValues.Preserve })
                });
            }
            data.Append(row);
        }
        worksheet.Worksheet.Save();
        workbook.Workbook.Save();
    }

    private static string ReadCell(S.Cell cell, string[] sharedStrings)
    {
        var value = cell.CellValue?.Text ?? "";
        if (cell.DataType?.Value == S.CellValues.InlineString)
            return cell.InlineString?.InnerText ?? "";
        if (cell.DataType?.Value == S.CellValues.SharedString)
        {
            if (!int.TryParse(value, out var index) || index < 0 || index >= sharedStrings.Length)
                throw new InvalidDataException("Некоректне посилання на текст клітинки Excel.");
            return sharedStrings[index];
        }
        if (cell.DataType?.Value == S.CellValues.Boolean)
            return value == "1" ? "TRUE" : "FALSE";

        return value;
    }

    private static int ColumnIndex(string reference)
    {
        var column = 0;
        foreach (var character in reference)
        {
            if (character is < 'A' or > 'Z')
                break;
            column = column * 26 + character - 'A' + 1;
            if (column > MaximumColumns)
                break;
        }
        return column - 1;
    }
}
