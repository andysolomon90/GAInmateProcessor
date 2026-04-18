using System.Text;

namespace GAInmateSearch.Processing;

public sealed class InmateSearchResultFileWriter
{
    public string WriteResults(
        string sourceFilePath,
        IReadOnlyList<string> headers,
        IReadOnlyList<InmateSearchResultRow> results)
    {
        var outputPath = BuildOutputPath(sourceFilePath, "-results");
        WriteResultsFile(outputPath, headers, results);
        return outputPath;
    }

    public string WriteFilteredResults(
        string sourceFilePath,
        IReadOnlyList<string> headers,
        IReadOnlyList<FilteredInmateSearchResultRow> results)
    {
        if (string.IsNullOrWhiteSpace(sourceFilePath))
        {
            throw new ArgumentException("A source file path is required.", nameof(sourceFilePath));
        }

        var outputPath = BuildOutputPath(sourceFilePath, "_filteredResults");

        using var writer = new StreamWriter(outputPath, false, Encoding.UTF8);

        var includedColumnIndexes = headers
            .Select((header, index) => new { header, index })
            .Where(static item =>
                !string.Equals(item.header, "Month", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(item.header, "Date", StringComparison.OrdinalIgnoreCase))
            .Select(static item => item.index)
            .ToArray();

        var outputHeaders = includedColumnIndexes
            .Select(index => headers[index])
            .Concat(
            [
                "Filter Reasons"
            ]);

        writer.WriteLine(string.Join(",", outputHeaders.Select(EscapeCsv)));

        foreach (var result in results)
        {
            var transformedColumns = BuildFilteredOutputColumns(headers, result);
            var values = includedColumnIndexes
                .Select(index => index < transformedColumns.Count ? transformedColumns[index] : string.Empty)
                .Concat(
                [
                    string.Join("; ", result.Reasons)
                ]);

            writer.WriteLine(string.Join(",", values.Select(EscapeCsv)));
        }

        return outputPath;
    }

    private static IReadOnlyList<string> BuildFilteredOutputColumns(
        IReadOnlyList<string> headers,
        FilteredInmateSearchResultRow result)
    {
        var columns = result.Result.SourceColumns.ToArray();
        var institutionOverride = result.PrisonMismatchInstitutionOverride;

        if (institutionOverride is null)
        {
            return columns;
        }

        SetColumnValue(headers, columns, "Prison Name", institutionOverride.InstitutionName);
        SetColumnValue(headers, columns, "Address 1", institutionOverride.Address);
        SetColumnValue(headers, columns, "City", institutionOverride.City);
        SetColumnValue(headers, columns, "State", institutionOverride.State);
        SetColumnValue(headers, columns, "Zip", institutionOverride.Zip);

        return columns;
    }

    private static void SetColumnValue(
        IReadOnlyList<string> headers,
        string[] columns,
        string headerName,
        string value)
    {
        var index = FindHeaderIndex(headers, headerName);
        if (index >= 0 && index < columns.Length)
        {
            columns[index] = value;
        }
    }

    private static int FindHeaderIndex(IReadOnlyList<string> headers, string headerName)
    {
        for (var index = 0; index < headers.Count; index++)
        {
            if (string.Equals(headers[index], headerName, StringComparison.OrdinalIgnoreCase))
            {
                return index;
            }
        }

        return -1;
    }

    private static string BuildOutputPath(string sourceFilePath, string suffix)
    {
        if (string.IsNullOrWhiteSpace(sourceFilePath))
        {
            throw new ArgumentException("A source file path is required.", nameof(sourceFilePath));
        }

        var directory = Path.GetDirectoryName(sourceFilePath) ?? AppContext.BaseDirectory;
        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(sourceFilePath);
        return Path.Combine(directory, $"{fileNameWithoutExtension}{suffix}.csv");
    }

    private static void WriteResultsFile(
        string outputPath,
        IReadOnlyList<string> headers,
        IReadOnlyList<InmateSearchResultRow> results)
    {
        using var writer = new StreamWriter(outputPath, false, Encoding.UTF8);

        var outputHeaders = headers
            .Concat(
            [
                "GDC ID",
                "Record Found",
                "Name",
                "Current Status",
                "Most Recent Institution",
                "Error Message"
            ]);

        writer.WriteLine(string.Join(",", outputHeaders.Select(EscapeCsv)));

        foreach (var result in results)
        {
            var values = result.SourceColumns
                .Concat(
                [
                    result.GdcId,
                    result.RecordFound ? "Yes" : "No",
                    result.Name,
                    result.CurrentStatus,
                    result.MostRecentInstitution,
                    result.ErrorMessage
                ]);

            writer.WriteLine(string.Join(",", values.Select(EscapeCsv)));
        }
    }

    private static string EscapeCsv(string? value)
    {
        var content = value ?? string.Empty;
        var escaped = content.Replace("\"", "\"\"");
        return $"\"{escaped}\"";
    }
}
