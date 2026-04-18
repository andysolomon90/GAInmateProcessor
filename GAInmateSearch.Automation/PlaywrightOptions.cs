namespace GAInmateSearch.Automation;

public sealed class PlaywrightOptions
{
    public required string QueryUrl { get; init; }

    public bool Headless { get; init; } = true;

    public int TimeoutMilliseconds { get; init; } = 30_000;

    public static PlaywrightOptions FromArgs(string[] args)
    {
        var queryUrl = args
            .FirstOrDefault(static arg => arg.StartsWith("--url=", StringComparison.OrdinalIgnoreCase))
            ?.Split('=', 2)[1]
            ?? "https://services.gdc.ga.gov/GDC/OffenderQuery/jsp/OffQryRedirector.jsp";

        var timeoutMilliseconds = args
            .FirstOrDefault(static arg => arg.StartsWith("--timeout-ms=", StringComparison.OrdinalIgnoreCase))
            is { } timeoutArg
            && int.TryParse(timeoutArg.Split('=', 2)[1], out var parsedTimeout)
            && parsedTimeout > 0
                ? parsedTimeout
                : 30_000;

        var headless = !args.Any(static arg =>
            string.Equals(arg, "--headed", StringComparison.OrdinalIgnoreCase));

        return new PlaywrightOptions
        {
            QueryUrl = queryUrl,
            Headless = headless,
            TimeoutMilliseconds = timeoutMilliseconds
        };
    }
}
