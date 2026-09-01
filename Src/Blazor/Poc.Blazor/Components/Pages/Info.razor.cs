using Microsoft.Extensions.Configuration;

namespace Poc.Blazor.Components.Pages;

public partial class Info
{
    private readonly IConfiguration _configuration;

    public Info(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string MyVar1 => _configuration?.GetValue<string>("MyVar1") ?? string.Empty;
    private string MyVar2 => _configuration?.GetValue<string>("MyVar2:MyVar2") ?? string.Empty;
    private string MyVar3 => _configuration?.GetValue<string>("MyVar3:MyVar3") ?? string.Empty;

    private string MySecret1 => _configuration?.GetValue<string>("MySecret1") ?? string.Empty;
    private string MySecret2 => _configuration?.GetValue<string>("MySecret2:MySecret2") ?? string.Empty;
    private string MySecret3 => _configuration?.GetValue<string>("MySecret3:MySecret3") ?? string.Empty;

    private string ConnectionString => _configuration?.GetConnectionString("MsSql") ?? string.Empty;

    private string Pwd1 => _configuration?.GetValue<string>("ASPNETCORE_Kestrel:Certificates:Default:Password") ?? string.Empty;
    private string Pwd2 => _configuration?.GetValue<string>("Kestrel:Certificates:Default:Password") ?? string.Empty;

    private string Path1 => _configuration?.GetValue<string>("ASPNETCORE_Kestrel:Certificates:Default:Path") ?? string.Empty;
    private string Path2 => _configuration?.GetValue<string>("Kestrel:Certificates:Default:Path") ?? string.Empty;
}
