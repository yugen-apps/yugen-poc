//using Azure.Core;
//using Azure.Identity;
//using Azure.Security.KeyVault.Secrets;
//using Microsoft.AspNetCore.Components;
//using Microsoft.Extensions.Configuration;
//using Poc.Auth.Blazor.Models;
//using System;
//using System.Collections.Generic;
//using System.Text.Json;
//using System.Threading.Tasks;

//namespace Poc.Auth.Blazor.Old;

//public partial class KeyVault
//{
//    private TokenCredential? _azureTokenCredential;

//    [Inject]
//    public IConfiguration Configuration { get; set; } = null!;

//    protected override async Task OnInitializedAsync()
//    {
//        await GetSecrets();
//    }

//    private TokenCredential GetAzureTokenCredential()
//    {
//        var entraId = Configuration.GetSection("EntraId");
//        var tenantId = entraId.GetValue<string>("TenantId");
//        var clientId = entraId.GetValue<string>("ClientId");
//        var clientSecret = entraId.GetValue<string>("ClientSecret");

//        return _azureTokenCredential ??= new ClientSecretCredential(tenantId, clientId, clientSecret);
//    }

//    private async Task GetSecrets()
//    {
//        try
//        {
//            Uri kvUri = new("https://tmp-key-vault-2.vault.azure.net/");

//            var options = new SecretClientOptions
//            {
//                Retry =
//                    {
//                        Delay = TimeSpan.FromSeconds(2),
//                        MaxDelay = TimeSpan.FromSeconds(16),
//                        MaxRetries = 5,
//                        Mode = RetryMode.Exponential
//                    }
//            };

//            SecretClient secretClient = new(kvUri, GetAzureTokenCredential());

//            var propertiesOfSecrets = secretClient.GetPropertiesOfSecretsAsync();

//            List<string> allSecrets = new();

//            await foreach (var secretProperty in propertiesOfSecrets)
//            {
//                var response = await secretClient.GetSecretAsync(secretProperty.Name);

//                allSecrets.Add($"{response.Value.Name}:{response.Value.Value}");
//            }

//            var secretsString = JsonSerializer.Serialize(allSecrets, new JsonSerializerOptions { WriteIndented = true });
//        }
//        catch (Exception exception)
//        {
//            var secretExceptionString = JsonSerializer.Serialize(new ExceptionInfo(exception), new JsonSerializerOptions { WriteIndented = true });
//        }
//    }
//}