using Microsoft.VisualBasic.FileIO;

namespace GAInmateSearch.Processing;

public sealed class InstitutionInfoReader
{
    public IReadOnlyList<InstitutionInfoRecord> Read(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("An institution info file path is required.", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("The institution info file could not be found.", filePath);
        }

        using var parser = new TextFieldParser(filePath);
        parser.TextFieldType = FieldType.Delimited;
        parser.SetDelimiters(",");
        parser.HasFieldsEnclosedInQuotes = true;

        if (parser.EndOfData)
        {
            return Array.Empty<InstitutionInfoRecord>();
        }

        var headers = parser.ReadFields() ?? Array.Empty<string>();
        var saintsNameIndex = FindHeaderIndex(headers, "SaintsName");
        var institutionNameIndex = FindHeaderIndex(headers, "InstitutionName");
        var addressIndex = FindHeaderIndex(headers, "Address");
        var cityIndex = FindHeaderIndex(headers, "City");
        var stateIndex = FindHeaderIndex(headers, "State");
        var zipIndex = FindHeaderIndex(headers, "Zip");

        var records = new List<InstitutionInfoRecord>();

        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields() ?? Array.Empty<string>();
            records.Add(new InstitutionInfoRecord
            {
                SaintsName = ReadField(fields, saintsNameIndex),
                InstitutionName = ReadField(fields, institutionNameIndex),
                Address = ReadField(fields, addressIndex),
                City = ReadField(fields, cityIndex),
                State = ReadField(fields, stateIndex),
                Zip = ReadField(fields, zipIndex)
            });
        }

        return records;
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

    private static string ReadField(IReadOnlyList<string> fields, int index)
    {
        if (index < 0 || index >= fields.Count)
        {
            return string.Empty;
        }

        return fields[index].Trim();
    }
}
