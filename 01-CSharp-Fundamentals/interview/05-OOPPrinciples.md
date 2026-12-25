# Lesson 05 — Interview questions

## Basic
1. Name and explain the four OOP principles.
2. How does encapsulation differ from abstraction?
3. What is an is-a relationship? What is a has-a relationship?
4. What is runtime polymorphism?
5. Does C# support multiple class inheritance?

## Intermediate
1. What is the difference between method overloading and overriding?
2. Why must an overridable base method be virtual, abstract, or override?
3. What does base(...) do in a derived constructor?
4. What is the difference between override and hiding a method with new?
5. When should you prefer composition over inheritance?

## Advanced / scenarios
1. A service uses a switch on every document type to calculate its behavior. How can polymorphism help? When might a switch still be reasonable?
2. A derived class breaks an invariant established by its base type. Why is this a problem?
3. How would you replace a notification implementation without changing the service that consumes it?
4. How would you design state transitions to prevent an invalid order?
5. Why can exposing a mutable internal collection break encapsulation?

## Predict the output
```csharp
class Base
{
    public virtual string Print() => "Base";
}
class Derived : Base
{
    public override string Print() => "Derived";
}
```
Inside Main:
```csharp
Base item = new Derived();
Console.WriteLine(item.Print());
```

## Answer log
- Learner answers:
- Feedback:
- Topics to revisit:
