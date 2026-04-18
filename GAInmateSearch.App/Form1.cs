using GAInmateSearch.Automation;
using GAInmateSearch.Processing;

namespace GAInmateSearch.App;

public partial class Form1 : Form
{
    private readonly CsvFileProcessor csvFileProcessor = new();
    private readonly InmateSearchAutomation inmateSearchAutomation = new();
    private readonly InmateSearchResultFileWriter resultFileWriter = new();
    private readonly InmateSearchResultFilter resultFilter = new();
    private readonly InstitutionInfoReader institutionInfoReader = new();
    private readonly OpenFileDialog csvFileDialog = new()
    {
        Title = "Select CSV File",
        Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
        DefaultExt = "csv",
        CheckFileExists = true,
        Multiselect = false
    };

    public Form1()
    {
        InitializeComponent();
    }

    private void SearchButton_Click(object sender, EventArgs e)
    {
        if (csvFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        selectedFileTextBox.Text = csvFileDialog.FileName;
        processingSummaryLabel.Text = "Ready to process the selected CSV file.";
    }

    private async void ProcessInmate_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(selectedFileTextBox.Text))
        {
            MessageBox.Show(
                this,
                "Choose a CSV file before processing.",
                "No File Selected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        try
        {
            ToggleProcessingState(isProcessing: true);
            processingSummaryLabel.Text = "Reading the CSV file and launching Playwright...";

            var summary = csvFileProcessor.BuildSummary(selectedFileTextBox.Text);
            var rows = csvFileProcessor.ReadDataRows(selectedFileTextBox.Text);
            var requests = rows
                .Where(static row => row.Columns.Count > 1 && !string.IsNullOrWhiteSpace(row.Columns[1]))
                .Select(static row => new InmateSearchRequest
                {
                    SourceRowNumber = row.RowNumber,
                    SourceColumns = row.Columns,
                    GdcId = row.Columns[1].Trim()
                })
                .ToArray();

            if (requests.Length == 0)
            {
                throw new InvalidOperationException(
                    "The selected file does not contain any data rows with a GDC ID in the second column.");
            }

            var responses = await inmateSearchAutomation.SearchAsync(
                requests,
                new PlaywrightOptions
                {
                    QueryUrl = "https://services.gdc.ga.gov/GDC/OffenderQuery/jsp/OffQryRedirector.jsp",
                    Headless = false
                });

            var resultRows = responses
                .Select(static response => new InmateSearchResultRow
                {
                    SourceRowNumber = response.SourceRowNumber,
                    SourceColumns = response.SourceColumns,
                    GdcId = response.GdcId,
                    RecordFound = response.RecordFound,
                    Name = response.Name,
                    CurrentStatus = response.CurrentStatus,
                    MostRecentInstitution = response.MostRecentInstitution,
                    ErrorMessage = response.ErrorMessage
                })
                .OrderBy(static row => row.SourceRowNumber)
                .ToArray();

            var outputPath = resultFileWriter.WriteResults(
                selectedFileTextBox.Text,
                summary.Headers,
                resultRows);
            var institutionInfoPath = Path.Combine(
                AppContext.BaseDirectory,
                "InstitutionInfo",
                "InstitutionInfo.csv");
            var institutionInfoRecords = institutionInfoReader.Read(institutionInfoPath);
            var filteredResults = resultFilter.FilterResults(
                summary.Headers,
                resultRows,
                institutionInfoRecords);
            var filteredOutputPath = resultFileWriter.WriteFilteredResults(
                selectedFileTextBox.Text,
                summary.Headers,
                filteredResults);

            var foundCount = resultRows.Count(static row => row.RecordFound);
            var missingCount = resultRows.Length - foundCount;

            processingSummaryLabel.Text =
                $"Processed {resultRows.Length} rows. Found {foundCount} records and missed {missingCount}. Results saved to {outputPath}. Filtered results saved to {filteredOutputPath}.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                ex.Message,
                "CSV Processing Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            ToggleProcessingState(isProcessing: false);
        }
    }

    private void ToggleProcessingState(bool isProcessing)
    {
        searchButton.Enabled = !isProcessing;
        processButton.Enabled = !isProcessing;
        UseWaitCursor = isProcessing;
    }
}
