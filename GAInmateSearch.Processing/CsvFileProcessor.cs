using Microsoft.VisualBasic.FileIO;

namespace GAInmateSearch.Processing;

public sealed class CsvFileProcessor
{
    public CsvFileSummary BuildSummary(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("A CSV file path is required.", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("The selected CSV file could not be found.", filePath);
        }

        using var parser = new TextFieldParser(filePath);
        parser.TextFieldType = FieldType.Delimited;
        parser.SetDelimiters(",");
        parser.HasFieldsEnclosedInQuotes = true;

        if (parser.EndOfData)
        {
            return new CsvFileSummary
            {
                Headers = Array.Empty<string>(),
                DataRowCount = 0
            };
        }

        var headers = parser.ReadFields()?
            .Select(static header => header.Trim())
            .ToArray() ?? Array.Empty<string>();

        var rowCount = 0;

        while (!parser.EndOfData)
        {
            _ = parser.ReadFields();
            rowCount++;
        }

        return new CsvFileSummary
        {
            Headers = headers,
            DataRowCount = rowCount
        };
    }

    public IReadOnlyList<CsvDataRow> ReadDataRows(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("A CSV file path is required.", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("The selected CSV file could not be found.", filePath);
        }

        using var parser = new TextFieldParser(filePath);
        parser.TextFieldType = FieldType.Delimited;
        parser.SetDelimiters(",");
        parser.HasFieldsEnclosedInQuotes = true;

        if (parser.EndOfData)
        {
            return Array.Empty<CsvDataRow>();
        }

        _ = parser.ReadFields();

        var rows = new List<CsvDataRow>();
        var rowNumber = 1;

        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields() ?? Array.Empty<string>();
            rowNumber++;

            rows.Add(new CsvDataRow
            {
                RowNumber = rowNumber,
                Columns = fields
            });
        }

        return rows;
    }
}
