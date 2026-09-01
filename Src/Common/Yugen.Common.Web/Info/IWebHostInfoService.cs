using System.Collections.Generic;

namespace Yugen.Common.Web.Info;

public interface IWebHostInfoService
{
    Dictionary<string, string> Initialize();
}