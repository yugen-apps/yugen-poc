using Microsoft.Extensions.DependencyInjection;
using Poc.ConsoleApp.Commands;
using Yugen.Common.Spectre.Commands;
using Yugen.Common.Spectre.Extensions;

namespace Poc.ConsoleApp.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddCommands(this IServiceCollection services)
    {
        // Add Spectre Commands
        services.AddCommand<DefaultCommand>("Menu", cmd => { cmd.WithDescription("Default command that show the menu"); });
        services.AddCommand<DelegateCommand>(nameof(DelegateCommand));
        services.AddCommand<GroupingCommand>(nameof(GroupingCommand));
        services.AddCommand<HelloWorldCommand>(nameof(HelloWorldCommand), cmd => { cmd.WithAlias("h"); });
        services.AddCommand<JsonCommand>(nameof(JsonCommand));
        services.AddCommand<LifetimeCommand>(nameof(LifetimeCommand));
        services.AddCommand<RecursionCommand>(nameof(RecursionCommand));
        services.AddCommand<TaskCommand>(nameof(TaskCommand));
        services.AddCommand<ExitCommand>("Exit");
    }
}
