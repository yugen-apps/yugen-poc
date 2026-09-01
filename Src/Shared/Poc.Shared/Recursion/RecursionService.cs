using Microsoft.Extensions.Logging;

namespace Poc.Shared.Recursion;

public class RecursionService
{
    private readonly ILogger<RecursionService> _logger;

    public RecursionService(
        ILogger<RecursionService> logger)
    {
        _logger = logger;
    }

    public int Sum(int n)
    {
        // base condition
        if (n == 1)
        {
            return 1;
        }

        return n + Sum(n - 1);
    }
}
