using Poc.Shared.Grouping;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Threading;
using System.Threading.Tasks;

namespace Poc.ConsoleApp.Commands;

public class GroupingCommand : AsyncCommand
{
    private readonly IAnsiConsole _console;
    private readonly GroupingService _groupingService;

    public GroupingCommand(
        IAnsiConsole console,
        GroupingService groupingService)
    {
        _console = console;
        _groupingService = groupingService;
    }

    public override async Task<int> ExecuteAsync(CommandContext commandContext, CancellationToken cancellationToken)
    {
        _console.WriteLine("Test Grouped Titles...");
        var result = await _groupingService.TestGroupedTitles();
        foreach (var item in result)
        {
            _console.WriteLine($"{item.Id} {item.CurrencyId} {item.LicenseModelId}");
        }

        _console.WriteLine("Test Unique Titles...");
        result = await _groupingService.TestUniqueTitles();
        foreach (var item in result)
        {
            _console.WriteLine($"{item.Id} {item.CurrencyId} {item.LicenseModelId}");
        }

        _console.Prompt(
            new TextPrompt<string>("...")
                .AllowEmpty());

        return 0;
    }
}