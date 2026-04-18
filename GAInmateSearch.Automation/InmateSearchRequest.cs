namespace GAInmateSearch.Automation;

public sealed class InmateSearchRequest
{
    public required int SourceRowNumber { get; init; }

    public required IReadOnlyList<string> SourceColumns { get; init; }

    public required string GdcId { get; init; }
}
