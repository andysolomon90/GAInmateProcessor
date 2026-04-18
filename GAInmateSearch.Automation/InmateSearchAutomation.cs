using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace GAInmateSearch.Automation;

public sealed partial class InmateSearchAutomation
{
    public async Task<IReadOnlyList<InmateSearchResponse>> SearchAsync(
        IReadOnlyList<InmateSearchRequest> requests,
        PlaywrightOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(requests);
        ArgumentNullException.ThrowIfNull(options);

        if (requests.Count == 0)
        {
            return Array.Empty<InmateSearchResponse>();
        }

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = options.Headless
        });

        var responses = new List<InmateSearchResponse>(requests.Count);

        foreach (var request in requests)
        {
            cancellationToken.ThrowIfCancellationRequested();
            IPage? page = null;

            try
            {
                page = await browser.NewPageAsync();
                page.SetDefaultTimeout(options.TimeoutMilliseconds);

                await NavigateToSearchFormAsync(page, options);
                await SetSearchFormValuesAsync(page, request.GdcId);
                await SubmitSearchAsync(page);

                responses.Add(await ReadResultAsync(page, request));
            }
            catch (Exception ex)
            {
                responses.Add(new InmateSearchResponse
                {
                    SourceRowNumber = request.SourceRowNumber,
                    SourceColumns = request.SourceColumns,
                    GdcId = request.GdcId,
                    RecordFound = false,
                    ErrorMessage = ex.Message
                });
            }
            finally
            {
                if (page is not null)
                {
                    await page.CloseAsync();
                }
            }
        }

        return responses;
    }

    public async Task<AutomationResult> RunAsync(PlaywrightOptions options)
    {
        var request = new InmateSearchRequest
        {
            SourceRowNumber = 1,
            SourceColumns = Array.Empty<string>(),
            GdcId = "100000"
        };

        var result = await SearchAsync([request], options);
        var output = JsonSerializer.Serialize(result, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        return new AutomationResult
        {
            Success = true,
            Message = "Inmate search automation completed.",
            Output = output
        };
    }

    private static async Task NavigateToSearchFormAsync(IPage page, PlaywrightOptions options)
    {
        await page.GotoAsync(options.QueryUrl, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle
        });

        await page.Locator("#submit2").ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.Locator("#vUnoCaseNoRadioButton").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Attached
        });
    }

    private static async Task SubmitSearchAsync(IPage page)
    {
        var submitButton = page.Locator("#NextButton2").First;
        await submitButton.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Attached
        });

        await submitButton.EvaluateAsync("button => request_is_valid(button.form)");

        try
        {
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
        catch (TimeoutException)
        {
        }

        await page.WaitForFunctionAsync(
            """
            () => {
                const bodyText = document.body?.innerText ?? "";
                const hasResultText =
                    bodyText.includes("NAME:") ||
                    bodyText.includes("Current Status:") ||
                    bodyText.includes("MOST RECENT INSTITUTION:");
                const searchInput = document.querySelector("#vOffenderId");
                return hasResultText || searchInput === null;
            }
            """);
    }

    private static async Task SetSearchFormValuesAsync(IPage page, string gdcId)
    {
        await page.EvaluateAsync(
            """
            args => {
                const dropdown = document.querySelector(args.dropdownSelector);
                if (!dropdown) {
                    throw new Error(`Could not find ${args.dropdownSelector}.`);
                }

                dropdown.value = "UNO_NO";
                dropdown.dispatchEvent(new Event("input", { bubbles: true }));
                dropdown.dispatchEvent(new Event("change", { bubbles: true }));

                const input = document.querySelector(args.inputSelector);
                if (!input) {
                    throw new Error(`Could not find ${args.inputSelector}.`);
                }

                input.value = args.offenderId;
                input.dispatchEvent(new Event("input", { bubbles: true }));
                input.dispatchEvent(new Event("change", { bubbles: true }));
            }
            """,
            new
            {
                dropdownSelector = "#vUnoCaseNoRadioButton",
                inputSelector = "#vOffenderId",
                offenderId = gdcId
            });
    }

    private static async Task<InmateSearchResponse> ReadResultAsync(IPage page, InmateSearchRequest request)
    {
        var bodyText = await page.Locator("body").InnerTextAsync();
        if (await page.Locator("#vOffenderId").CountAsync() > 0 &&
            !bodyText.Contains("NAME:", StringComparison.OrdinalIgnoreCase) &&
            !bodyText.Contains("Current Status:", StringComparison.OrdinalIgnoreCase))
        {
            return new InmateSearchResponse
            {
                SourceRowNumber = request.SourceRowNumber,
                SourceColumns = request.SourceColumns,
                GdcId = request.GdcId,
                RecordFound = false,
                ErrorMessage = "The search form remained on screen after submission, so no result page was detected."
            };
        }

        var nameFromHeader = await TryReadNameAsync(page);
        var name = nameFromHeader ?? MatchLabelValue(bodyText, NameRegex());

        return new InmateSearchResponse
        {
            SourceRowNumber = request.SourceRowNumber,
            SourceColumns = request.SourceColumns,
            GdcId = request.GdcId,
            RecordFound = !string.IsNullOrWhiteSpace(name),
            Name = name ?? string.Empty,
            CurrentStatus = MatchLabelValue(bodyText, CurrentStatusRegex()) ?? string.Empty,
            MostRecentInstitution = MatchLabelValue(bodyText, MostRecentInstitutionRegex()) ?? string.Empty
        };
    }

    private static async Task<string?> TryReadNameAsync(IPage page)
    {
        var locator = page.Locator("xpath=//h4[contains(normalize-space(.), 'NAME:')]");
        if (await locator.CountAsync() == 0)
        {
            return null;
        }

        var text = (await locator.First.InnerTextAsync()).Trim();
        return text.Replace("NAME:", string.Empty, StringComparison.OrdinalIgnoreCase).Trim();
    }

    private static string? MatchLabelValue(string source, Regex regex)
    {
        var match = regex.Match(source);
        if (!match.Success)
        {
            return null;
        }

        return match.Groups["value"].Value.Trim();
    }

    [GeneratedRegex(@"NAME:\s*(?<value>[^\r\n]+)", RegexOptions.IgnoreCase)]
    private static partial Regex NameRegex();

    [GeneratedRegex(@"Current\s+Status:\s*(?<value>[^\r\n]+)", RegexOptions.IgnoreCase)]
    private static partial Regex CurrentStatusRegex();

    [GeneratedRegex(@"MOST\s+RECENT\s+INSTITUTION:\s*(?<value>[^\r\n]+)", RegexOptions.IgnoreCase)]
    private static partial Regex MostRecentInstitutionRegex();
}
