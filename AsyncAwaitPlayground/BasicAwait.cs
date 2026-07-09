using System;
using System.Threading.Tasks;

public class BasicAwait
{
    static async Task Main()
    {
        Console.WriteLine("Async/Await Playground starting...");

        Console.WriteLine("Press ENTER to start the demo.");
        Console.ReadLine();

        await RunAsyncDemo();

        Console.WriteLine("Demo finished. Press ENTER to exit.");
        Console.ReadLine();
    }

    static async Task RunAsyncDemo()
    {
        Console.WriteLine("RunAsyncDemo started...");

        await SimpleDelayAsync();

        Console.WriteLine("RunAsyncDemo finished.");
    }

    static async Task SimpleDelayAsync()
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] SimpleDelayAsync: starting");
        await Task.Delay(2000); // wait 2 seconds asynchronously
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] SimpleDelayAsync: finished");
    }
}