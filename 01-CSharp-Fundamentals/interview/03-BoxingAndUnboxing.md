# Lesson 03 — Interview questions

## Basic
1. What is boxing? Give a C# example.
2. What is unboxing? Is the conversion explicit or implicit?
3. What happens to the original value when a boxed copy is modified or replaced?
4. Is assigning a string to object boxing?
5. Why does List<int> usually avoid the boxing required by ArrayList when storing ints?

## Intermediate
1. Why does (long)(object)10 fail, while (long)(int)(object)10 succeeds?
2. What occurs when null is unboxed into int?
3. How does boxing an int? with and without a value behave?
4. Why can assigning a struct to an implemented interface cause boxing?
5. Do generics always eliminate boxing? Explain a counterexample.

## Advanced and scenario-based
1. An API processes millions of integers through an object-based collection. How would you identify boxing overhead and improve the design?
2. Can a boxing allocation be removed by the JIT? What must remain true?
3. What is the distinction between copying a boxed value and copying a reference to a boxed value?
4. How would you compare allocation pressure of ArrayList and List<int> fairly?
5. What are the trade-offs of object-based APIs versus generic APIs?

## Predict the outcome
```csharp
int x = 5;
object o = x;
x = 9;
Console.WriteLine(o);
```
```csharp
object o = 5;
long result = (long)o;
```
```csharp
int? n = null;
object? o = n;
int? result = (int?)o;
```

## Answer log
- Learner answers:
- Feedback:
- Topics to revisit:
