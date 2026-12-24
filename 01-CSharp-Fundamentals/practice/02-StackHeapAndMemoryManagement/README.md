# Practice — Stack, heap and memory management

Run the starter project using the .NET 10 SDK:
```sh
dotnet run
```

Implement the exercises yourself in Program.cs. No completed solutions are provided.

1. Create three methods that call each other, printing before and after each nested call. Predict the output, then step into each method with a debugger and inspect the call stack.
2. Define an Employee class and a method that creates an Employee and returns it. Use and modify the object in the caller after the method returns. Explain why the object is still reachable.
3. Write a small synchronous loop allocating arrays, warm up before measuring, and compare GC.GetAllocatedBytesForCurrentThread() before and after the workload. Keep allocations observable; explain what the measurement means. Do not assume an exact byte count.
4. Create a collection of objects, then remove or clear the entries after using them. Explain which references are retained and when objects can become eligible for GC. Do not infer immediate collection. Never intentionally cause stack overflow or exhaust memory.

## Review
- What did you observe in the debugger?
- Why is object lifetime different from method lifetime?
- What is the difference between allocation and retained memory?
