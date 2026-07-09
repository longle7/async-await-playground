Console.WriteLine("Async/Await Playground starting..");

Console.WriteLine("Press ENTER to start the demo");
Console.ReadLine();

await RunAsyncDemo();

Console.WriteLine("Demo finished. Press ENTER to exit");
Console.ReadLine();

 /*
 * “In my console demo, I start a slow async operation with CookNoodlesAsync() but don’t await it immediately. 
 * That task uses await Task.Delay(5000) to simulate I/O. While that delay is running, the same thread continues 
 * executing a synchronous method (ReadBook) — showing that the thread isn’t blocked. After the book is read, 
 * I await noodlesTask to resume only when the async work is complete.”
 */


// CookNoodlesAsync uses await Task.Delay(5000) to simulate a slow async operation (like I/O). The delay task completes after 5 seconds without blocking the thread.
static async Task RunAsyncDemo()
{
    Console.WriteLine("RunAsyncDemo started...");

    // Start the slow async work (noodles) but don't await yet
    Task noodlesTask = CookNoodlesAsync();

    // While noodles are cooking, do other work on the same thread
    ReadBook();

    // Now wait for noodles to finish
    // Makes RunAsyncDemo() wait until the noodlesTask is complete
    // doesn't block the thread so other functions can run while noodlesTask is completing

    // if we do not have this await - the line under will print right after ReadBook() finishes
    // FIRE-AND-FORGET - DANGEROUS - if process ends early - async work might never finish
    await noodlesTask;

    Console.WriteLine("RunAsyncDemo finished.");
}

static async Task CookNoodlesAsync()
{
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Cooking noodles...");
    await Task.Delay(2000); // 5-second async delay
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Noodles cooked.");
}

static void ReadBook()
{
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Start reading a book...");

    // Simulate some CPU work with a loop
    for (int page = 1; page <= 5; page++)
    {
        Console.WriteLine($"Reading page {page}...");
        // Short blocking sleep just to make the output visible
        System.Threading.Thread.Sleep(500);
    }

    Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Finished reading the book.");
}

/*
// Boil water for 2 minutes
static async Task SimpleDelayAsync()
{
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] SimpleDelayAsync: starting");

    // Inside SimpleDelayAsync, await Task.Delay(2000) pauses that method until the delay task completes.
    await Task.Delay(2000); // wait 2 seconds asynchronously

    Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] SimpleDelayAsync: finished");
}
*/