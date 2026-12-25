# Lesson 04 — Interview questions

## Basic
1. What is a class? What is an object?
2. What does new do when creating an instance of a class?
3. What are fields, properties and methods?
4. What is a constructor? Does it have a return type?
5. What is the difference between an instance member and a static member?

## Intermediate
1. When does C# supply an implicit parameterless constructor?
2. How do constructor overloading and this(...) work?
3. What is the difference between an auto-property, a field and a computed property?
4. How do private, public, protected and internal differ?
5. What is the difference between an object initializer and a constructor?
6. What is the purpose of private set and get-only auto-properties?

## Advanced and scenarios
1. A public Stock setter accepts negative values. How would you preserve the object's invariants?
2. Two requests update static mutable state concurrently. What problems could arise?
3. Does each object contain its own copy of instance method code?
4. When would a DTO with public setters be appropriate instead of a behavior-rich domain class?
5. How would you test constructors and state-changing methods with invalid inputs?

## Predict
```csharp
class Counter
{
    public int Value { get; set; }
}

var a = new Counter { Value = 5 };
var b = new Counter { Value = 10 };
a.Value++;
Console.WriteLine(b.Value);
```
Assume the statements are inside an appropriate entry point.

## Answer log
- Learner answers:
- Feedback:
- Topics to revisit:
