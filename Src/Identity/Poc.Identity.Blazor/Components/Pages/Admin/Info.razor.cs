using Microsoft.Extensions.Configuration;
using Poc.Identity.Application.Features.Helpers.Commands;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Core.Info;
using Yugen.Common.Identity.Blazor.Features.Auth.DTOs;
using Yugen.Common.Identity.Blazor.Features.Auth.Services;
using Yugen.Common.Persistence.Cqrs;
using Yugen.Common.Web.Info;

namespace Poc.Identity.Blazor.Components.Pages.Admin;

public partial class Info
{
    private static JsonSerializerOptions _jsonSerializerOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private readonly IAuthService _authService;
    private readonly ISystemInfoService _systemInfoService;
    private readonly IWebHostInfoService _webHostInfoService;
    private readonly ICommandHandler<CanConnectCommand> _canConnect;
    private readonly IConfiguration _configuration;

    private Dictionary<string, string> _systemInfos = [];
    private Dictionary<string, string> _webHostEnvironmentInfos = [];
    private Dictionary<string, string> _configurationKeyValues = [];

    public bool Processing { get; set; }

    public string CanConnectText { get; set; } = "???";

    public CurrentUser? CurrentUser { get; set; }

    public string? AzureSqlConnectionString { get; set; }

    public string? SqlazureconnstrAzureSqlConnectionString { get; set; }

    public Info(
        IAuthService authService,
        ISystemInfoService systemInfoService,
        IWebHostInfoService webHostInfoService,
        ICommandHandler<CanConnectCommand> canConnect,
        IConfiguration configuration)
    {
        _authService = authService;
        _systemInfoService = systemInfoService;
        _webHostInfoService = webHostInfoService;
        _canConnect = canConnect;
        _configuration = configuration;
    }

    protected override async Task OnInitializedAsync()
    {
        _systemInfos = await _systemInfoService.InitializedAsync();

        _webHostEnvironmentInfos = _webHostInfoService.Initialize();

        _configurationKeyValues = _systemInfoService.AllConfigurationKeyValues(_configuration);

        CurrentUser = await _authService.GetCurrentUserAsync();
        if (CurrentUser?.IsAuthenticated == true)
        {
            AzureSqlConnectionString = _configuration?.GetConnectionString("AZURE_SQL_CONNECTIONSTRING");
            SqlazureconnstrAzureSqlConnectionString = _configuration?.GetConnectionString("SQLAZURECONNSTR_AZURE_SQL_CONNECTIONSTRING");
        }
    }


    private async Task CanConnectButtonOnClick()
    {
        Processing = true;

        await Task.Delay(500);

        CanConnectCommand command = new();
        var result = await _canConnect.Handle(command, CancellationToken.None);
        CanConnectText = $"{result.IsSuccess}";

        Processing = false;
    }
}
