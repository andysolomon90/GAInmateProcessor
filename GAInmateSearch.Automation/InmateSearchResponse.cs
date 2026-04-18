namespace GAInmateSearch.Automation;

public sealed class InmateSearchResponse
{
    public required int SourceRowNumber { get; init; }

    public required IReadOnlyList<string> SourceColumns { get; init; }

    public required string GdcId { get; init; }

    public bool RecordFound { get; init; }

    public string Name { get; init; } = string.Empty;

    public string CurrentStatus { get; init; } = string.Empty;

    public string MostRecentInstitution { get; init; } = string.Empty;

    public string ErrorMessage { get; init; } = string.Empty;
}
