# Value and reference types — practice

## Run

From this folder, use the .NET 10 SDK:

```bash
dotnet --list-sdks
dotnet run
```

Edit Program.cs yourself. No completed exercise solutions are included. Print actual and expected results and explain them in comments.

## Exercises

1. Declare an integer variable, assign it to a second integer variable, then modify the second. Print both.
2. Define an Employee class. Create an instance, copy its reference into another variable, mutate the employee through the second reference, then reassign the second reference to a different employee. Print both names after each step.
3. Write methods that take an integer and an Employee respectively. Try modifying both, then reassign the Employee parameter. Compare the caller's values.
4. Define a struct containing a List<int>. Copy it, modify the list through a copy, then replace the list in the copied struct. Explain the results.

## Self-check

- Can I predict the output before running the program?
- Can I explain which values or references get copied?
- Can I distinguish mutation from reassignment?
- Can I explain which parts of my struct copy may still be shared?
