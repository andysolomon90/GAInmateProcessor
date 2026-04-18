namespace GAInmateSearch.Automation;

public sealed class AutomationResult
{
    public required bool Success { get; init; }

    public required string Message { get; init; }

    public string Output { get; init; } = string.Empty;
}
