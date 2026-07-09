# Async/Await Playground (C# Console)

A small C# console app to practice and visualize how `async` and `await` work in .NET. It demonstrates:

- Non-blocking delays with `Task.Delay`
- Doing other work while an async operation is in progress
- Waiting for tasks to complete using `await` and `Task.WhenAll`

## Tech Stack

- C# / .NET 10
- Console application
- Visual Studio 2022
- Git & GitHub

## What the app demonstrates

1. **Simple async delay**

   Uses `await Task.Delay(...)` inside an async method to show that the method pauses without blocking the thread.

2. **Overlapping work**

   Starts a “slow” async method (simulated work with `Task.Delay`) and runs synchronous work (`ReadBook()`) on the same thread while the delay is in progress.

3. **Awaiting tasks**

   Shows how `await` controls when the calling method continues and why you await tasks instead of fire-and-forget.

## How to run

1. Clone the repo:

   ```bash
   git clone https://github.com/longle7/async-await-playground.git
   cd async-await-playground
   ```

2. Build and run:

   ```bash
   dotnet run
   ```

3. Follow the prompts in the console and watch the timestamps to see how async and await behave.

## Why this exists

This project was created to prepare for C# interviews and build an intuitive understanding of `async`/`await`, tasks, and non-blocking execution.