using GAInmateSearch.Automation;

var options = PlaywrightOptions.FromArgs(args);
var automation = new InmateSearchAutomation();

var result = await automation.RunAsync(options);

Console.WriteLine(result.Message);
if (!string.IsNullOrWhiteSpace(result.Output))
{
    Console.WriteLine(result.Output);
}

return result.Success ? 0 : 1;
