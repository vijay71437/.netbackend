# Boxing and unboxing — practice

Run using the .NET 10 SDK:
```sh
dotnet run
```

Write your own implementation in Program.cs.

1. Box an int, modify the original, then unbox and print both values. Explain why the results differ.
2. Box an int and attempt to unbox it as long. Catch the specific exception and print its type. Then demonstrate the correct unboxing followed by numeric widening. Also demonstrate the result of unboxing a null reference to int (handle the exception).
3. Create an ArrayList and a List<int> with equal initial capacity. Add the same number of integers to each. Warm up the code, measure current-thread allocated bytes before/after each loop, keep collections observable, and repeat. Explain why the allocation deltas differ; do not assume exact bytes or include unrelated console output in the measurement.
4. Box a nullable int with a value and one without a value; inspect runtime type safely and unbox them to int?. Define a struct implementing an interface, assign it to an interface variable, and explain the boxing behavior.

## Self-check
- What exactly is copied during boxing?
- Why is unboxing not a numeric conversion?
- What happens to null during nullable boxing and unboxing?
- Which collection would you choose for storing many integers, and why?
