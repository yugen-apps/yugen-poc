using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Yugen.Common.Core.Info;

public interface ISystemInfoService
{
    Dictionary<string, string> AllConfigurationKeyValues(IConfiguration configuration);
    Task<Dictionary<string, string>> InitializedAsync();
    string TestRead();
    string TestWrite();
}