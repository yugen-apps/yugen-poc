using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Poc.Shared.Tasks;

public class TaskService
{
    private readonly ILogger<TaskService> _logger;

    public TaskService(
        ILogger<TaskService> logger)
    {
        _logger = logger;
    }

    private List<string> _list = new();

    public async Task Test1()
    {
        Queue<int> a = new(2);

        LinkedList<int> b = new();

        for (var i = 0; i < 5; i++)
        {
            a.Enqueue(i);
        }

        _ = Task.Run(async () =>
        {
            for (var i = 0; i < 10; i++)
            {
                _list.Add(i.ToString());
                _logger.LogInformation($"add {i}");
                await Task.Delay(100);
            }
        });

        await Task.Delay(500);

        _ = Task.Run(() =>
        {
            foreach (var i in _list.ToArray())
            {
                _list.Remove(i);
                _logger.LogInformation($"remove {i}");
            }
        });

        //_console.Prompt(
        //    new TextPrompt<string>("...")
        //        .AllowEmpty());
    }

    private AutoResetEvent _event1 = new(false);

    public async Task Test2()
    {
        _logger.LogInformation("Press Enter to create three threads and start them.\r\n" +
                          "The threads wait on AutoResetEvent #1, which was created\r\n" +
                          "in the signaled state, so the first thread is released.\r\n" +
                          "This puts AutoResetEvent #1 into the unsignaled state.");
        //_console.Prompt(
        //    new TextPrompt<string>("...")
        //        .AllowEmpty());

        for (var i = 1; i < 4; i++)
        {
            Task t = new(ThreadProc);
            t.Start();
        }
        Thread.Sleep(250);

        for (var i = 0; i < 3; i++)
        {
            _logger.LogInformation("Press Enter to release another thread.");

            //_console.Prompt(
            //    new TextPrompt<string>("...")
            //        .AllowEmpty());

            _event1.Set();
            Thread.Sleep(250);
        }

    }

    private void ThreadProc()
    {
        _logger.LogInformation("{0} waits on AutoResetEvent #1.");
        if (_event1.WaitOne())
        {
            _logger.LogInformation("{0} is released from AutoResetEvent #1.");
            _logger.LogInformation("{0} ends.");
        }
        else
        {
            _logger.LogInformation("{0} time out.");
        }
    }
}
