namespace GAInmateSearch.Processing;

public sealed class CsvFileSummary
{
    public required IReadOnlyList<string> Headers { get; init; }

    public int ColumnCount => Headers.Count;

    public required int DataRowCount { get; init; }
}
