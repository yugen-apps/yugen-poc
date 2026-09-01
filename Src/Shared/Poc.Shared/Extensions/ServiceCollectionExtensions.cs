using Microsoft.Extensions.DependencyInjection;
using Poc.Shared.Delegates;
using Poc.Shared.Grouping;
using Poc.Shared.Lifetime;
using Poc.Shared.Recursion;
using Poc.Shared.Tasks;

namespace Poc.Shared.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddShared(this IServiceCollection services)
    {
        services.AddTransient<IOperationTransient, Operation>();
        services.AddScoped<IOperationScoped, Operation>();
        services.AddSingleton<IOperationSingleton, Operation>();

        services.AddTransient<OperationService>();
        //services.AddScoped<OperationService>();
        //services.AddSingleton<OperationService>();

        services.AddTransient<DelegateService>();
        services.AddTransient<GroupingService>();
        services.AddTransient<RecursionService>();
        services.AddTransient<TaskService>();
    }
}
