using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Poc.Auth.Blazor.Services.Graph;
using System;
using Yugen.Common.Core.Info;
using Yugen.Common.Web.Info;

namespace Poc.Auth.Blazor.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<AppGraphService>();
        services.AddScoped<UserGraphService>();
        services.AddScoped<ISystemInfoService, SystemInfoService>();
        services.AddScoped<IWebHostInfoService, WebHostInfoService>();
    }

    public static void InitializeServices(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AzureIdentityEventTracker>>();
        using AzureIdentityEventTracker tracker = new(logger);
    }

    //IConfiguration
    //var appConfig = configuration.Get<AppConfig>();
    //IConfigurationSection section = builder.Configuration.GetSection("DownstreamApi");        
    //string? test = configuration.GetValue<string>("Test");

    //IOptions
    //services.Configure<EntraIdOptions>(configuration.GetSection("EntraId"));
}
