namespace GAInmateSearch.Processing;

public sealed class CsvDataRow
{
    public required int RowNumber { get; init; }

    public required IReadOnlyList<string> Columns { get; init; }
}
