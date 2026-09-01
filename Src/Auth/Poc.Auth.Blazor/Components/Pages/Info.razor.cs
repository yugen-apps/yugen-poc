using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Yugen.Common.Core.Info;
using Yugen.Common.Web.Info;

namespace Poc.Auth.Blazor.Components.Pages;

public partial class Info
{
    private static JsonSerializerOptions _jsonSerializerOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private readonly ISystemInfoService _systemInfoService;
    private readonly IWebHostInfoService _webHostInfoService;
    private readonly IConfiguration _configuration;

    private Dictionary<string, string> _systemInfos = [];
    private Dictionary<string, string> _webHostEnvironmentInfos = [];
    private Dictionary<string, string> _configurationKeyValues = [];

    public Info(
        ISystemInfoService systemInfoService,
        IWebHostInfoService webHostInfoService,
        IConfiguration configuration)
    {
        _systemInfoService = systemInfoService;
        _webHostInfoService = webHostInfoService;
        _configuration = configuration;
    }

    protected override async Task OnInitializedAsync()
    {
        _systemInfos = await _systemInfoService.InitializedAsync();

        _webHostEnvironmentInfos = _webHostInfoService.Initialize();

        _configurationKeyValues = _systemInfoService.AllConfigurationKeyValues(_configuration);
    }
}