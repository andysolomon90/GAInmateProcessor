using System.Text.RegularExpressions;

namespace GAInmateSearch.Processing;

public sealed partial class InmateSearchResultFilter
{
    public IReadOnlyList<FilteredInmateSearchResultRow> FilterResults(
        IReadOnlyList<string> headers,
        IReadOnlyList<InmateSearchResultRow> results,
        IReadOnlyList<InstitutionInfoRecord>? institutionInfoRecords = null)
    {
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(results);

        var contactIndex = FindHeaderIndex(headers, "Contact");
        var prisonNameIndex = FindHeaderIndex(headers, "Prison Name");

        var filteredResults = new List<FilteredInmateSearchResultRow>();

        foreach (var result in results)
        {
            var reasons = new List<string>();
            InstitutionInfoRecord? prisonMismatchOverride = null;

            if (!result.RecordFound)
            {
                reasons.Add("ID was not found");
            }
            else
            {
                if (!IsActiveStatus(result.CurrentStatus))
                {
                    reasons.Add(result.CurrentStatus);
                }
                else
                {
                    if (contactIndex >= 0)
                    {
                        var contact = GetSourceValue(result, contactIndex);
                        if (!NamesMatch(contact, result.Name))
                        {
                            contact = result.Name;
                            reasons.Add("Name Mismatch");
                        }
                    }

                    if (prisonNameIndex >= 0)
                    {
                        var prisonName = GetSourceValue(result, prisonNameIndex);
                        if (!InstitutionsMatch(prisonName, result.MostRecentInstitution) &&
                            !InstitutionsMatch(prisonName.Replace("SP", "STATE PRISON"), result.MostRecentInstitution) &&
                              !InstitutionsMatch(prisonName.Replace("WF", "WOMEN'S FACILITY"), result.MostRecentInstitution))
                        {
                            //if there is no saints name then the prison name should match most recent institution
                            // search by saints name to see
                            var matchedInstitution = FindInstitutionInfoRecordBySaintsName(
                                institutionInfoRecords,
                                prisonName);

                            // checks if entry for saints name matches the most recent institution name
                            var saintsNameMatches = matchedInstitution is not null &&
                                (SaintsPrisonNameMatchesMostRecentPrisonName(matchedInstitution, result.MostRecentInstitution));

                            if (!saintsNameMatches)
                            {
                                // pull info by institution name to display in spreadsheet
                                var matchedInstitutionToRecord = FindInstitutionInfoRecord(
                                institutionInfoRecords,
                                result.MostRecentInstitution);

                                if (matchedInstitutionToRecord is null)
                                    matchedInstitutionToRecord = new InstitutionInfoRecord
                                    { Address = string.Empty, InstitutionName = result.MostRecentInstitution, SaintsName = string.Empty };

                                reasons.Add("Wrong Inst");
                                prisonMismatchOverride = matchedInstitutionToRecord;
                            }
                        }
                    }
                }
            }

            if (reasons.Count == 0)
            {
                continue;
            }

            filteredResults.Add(new FilteredInmateSearchResultRow
            {
                Result = result,
                Reasons = reasons,
                PrisonMismatchInstitutionOverride = prisonMismatchOverride
            });
        }

        return filteredResults;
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

    private static string GetSourceValue(InmateSearchResultRow result, int columnIndex)
    {
        if (columnIndex < 0 || columnIndex >= result.SourceColumns.Count)
        {
            return string.Empty;
        }

        return result.SourceColumns[columnIndex].Trim();
    }

    private static bool NamesMatch(string contact, string returnedName)
    {
        var normalizedContact = ParseContactName(contact);
        var normalizedReturnedName = ParseReturnedName(returnedName);

        return
            !string.IsNullOrWhiteSpace(normalizedContact.FirstName) &&
            !string.IsNullOrWhiteSpace(normalizedContact.LastName) &&
            string.Equals(normalizedContact.FirstName, normalizedReturnedName.FirstName, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(normalizedContact.LastName, normalizedReturnedName.LastName, StringComparison.OrdinalIgnoreCase);
    }

    private static bool InstitutionsMatch(string prisonName, string mostRecentInstitution)
    {
        return string.Equals(
            NormalizeValue(prisonName),
            NormalizeValue(mostRecentInstitution),
            StringComparison.OrdinalIgnoreCase);
    }

    private static InstitutionInfoRecord? FindInstitutionInfoRecord(
        IReadOnlyList<InstitutionInfoRecord>? institutionInfoRecords,
        string mostRecentInstitution)
    {
        if (institutionInfoRecords is null)
        {
            return null;
        }

        var normalizedInstitution = NormalizeValue(mostRecentInstitution);
        if (string.IsNullOrWhiteSpace(normalizedInstitution))
        {
            return null;
        }

        return institutionInfoRecords.FirstOrDefault(record =>
            string.Equals(
                NormalizeValue(record.InstitutionName),
                normalizedInstitution,
                StringComparison.OrdinalIgnoreCase));
    }

    private static InstitutionInfoRecord? FindInstitutionInfoRecordBySaintsName(
        IReadOnlyList<InstitutionInfoRecord>? institutionInfoRecords,
        string saintsName)
    {
        if (institutionInfoRecords is null)
        {
            return null;
        }

        var normalizedInstitution = NormalizeValue(saintsName);
        if (string.IsNullOrWhiteSpace(normalizedInstitution))
        {
            return null;
        }

        return institutionInfoRecords.FirstOrDefault(record =>
            string.Equals(
                NormalizeValue(record.SaintsName),
                normalizedInstitution,
                StringComparison.OrdinalIgnoreCase));
    }

    private static bool SaintsNameMatchesPrisonName(
        InstitutionInfoRecord institutionInfoRecord,
        string prisonName)
    {
        var normalizedPrisonName = NormalizeValue(prisonName);
        if (string.IsNullOrWhiteSpace(normalizedPrisonName))
        {
            return false;
        }

        return string.Equals(
            NormalizeValue(institutionInfoRecord.SaintsName),
            normalizedPrisonName,
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool SaintsPrisonNameMatchesMostRecentPrisonName(
        InstitutionInfoRecord institutionInfoRecord,
        string mostRecentPrisonName)
    {
        var normalizedPrisonName = NormalizeValue(mostRecentPrisonName);
        if (string.IsNullOrWhiteSpace(normalizedPrisonName))
        {
            return false;
        }

        return string.Equals(
            NormalizeValue(institutionInfoRecord.InstitutionName),
            normalizedPrisonName,
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsActiveStatus(string currentStatus)
    {
        return string.Equals(
            NormalizeValue(currentStatus),
            "ACTIVE",
            StringComparison.OrdinalIgnoreCase);
    }

    private static (string FirstName, string LastName) ParseContactName(string contact)
    {
        var parts = SplitWords(contact);
        if (parts.Length < 2)
        {
            return (string.Empty, string.Empty);
        }

        return (parts[0], parts[^1]);
    }

    private static (string FirstName, string LastName) ParseReturnedName(string returnedName)
    {
        if (string.IsNullOrWhiteSpace(returnedName))
        {
            return (string.Empty, string.Empty);
        }

        var commaParts = returnedName.Split(',', 2, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (commaParts.Length == 2)
        {
            var lastName = SplitWords(commaParts[0]).FirstOrDefault() ?? string.Empty;
            var firstName = SplitWords(commaParts[1]).FirstOrDefault() ?? string.Empty;
            return (firstName, lastName);
        }

        var words = SplitWords(returnedName);
        if (words.Length < 2)
        {
            return (string.Empty, string.Empty);
        }

        return (words[0], words[^1]);
    }

    private static string[] SplitWords(string value)
    {
        return WhitespaceRegex()
            .Split(NormalizeValue(value))
            .Where(static part => !string.IsNullOrWhiteSpace(part))
            .ToArray();
    }

    private static string NormalizeValue(string value)
    {
        return value.Trim().Replace(",", string.Empty);
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();
}
