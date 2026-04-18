namespace GAInmateSearch.Processing;

public sealed class FilteredInmateSearchResultRow
{
    public required InmateSearchResultRow Result { get; init; }

    public required IReadOnlyList<string> Reasons { get; init; }

    public InstitutionInfoRecord? PrisonMismatchInstitutionOverride { get; init; }
}
