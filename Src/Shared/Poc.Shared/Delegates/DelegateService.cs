using Microsoft.Extensions.Logging;
using System;

namespace Poc.Shared.Delegates;

public class DelegateService
{
    private readonly ILogger<DelegateService> _logger;

    public DelegateService(
        ILogger<DelegateService> logger)
    {
        _logger = logger;
    }

    public void Action(Action action)
    {
        action.Invoke();
    }

    public void Action(Action<string> action, string text)
    {
        action.Invoke(text);
    }

    public string Func(Func<string> func)
    {
        return func.Invoke();
    }
}
