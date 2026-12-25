# Lesson 04 — Classes and objects

## Class vs object
A class defines a reference type: its members describe state and behavior. An object is an instance of that type, typically created with new. Each object has its own instance state; two references can point to the same object. The CLR does not create a new copy of method code for every object.

```csharp
public class Customer
{
    public string Name { get; set; } = "";
    public void Greet() => Console.WriteLine($"Hello, {Name}");
}

var first = new Customer { Name = "Vijay" };
var second = new Customer { Name = "Rahul" };
first.Greet();
second.Greet();
```
Object initializer syntax calls an accessible constructor and then assigns members. It is not a replacement for constructor validation or business invariants.

## Fields and properties
A field stores data. A property exposes accessors and can add validation, compute a value, or restrict writes. An auto-property typically has a compiler-generated backing field.

```csharp
private decimal _price;
public decimal Price
{
    get => _price;
    set
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(nameof(value));
        _price = value;
    }
}
```

Use private fields and public properties/methods as appropriate. A property with a private setter can be updated by the class but not by ordinary external callers.

## Constructors
Constructors initialize instances, have the same name as the class and have no return type. A class without an explicitly declared instance constructor normally receives an implicit parameterless constructor. When you declare a parameterized constructor, the compiler no longer supplies that implicit constructor. Overloads can delegate using this(...).

```csharp
public class Ticket
{
    public string Title { get; }
    public Ticket(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));
        Title = title;
    }
}
```

Use constructors to establish required state and validity. A get-only auto-property can be assigned by its declaring class's constructor.

## Instance vs static
Instance members operate on an object and can use this. Static members belong to the type, not a particular object. Static methods cannot directly access instance members without an instance reference. Static state can be shared by callers; mutable static state requires care in concurrent backend services.

## Access modifiers
- public: accessible to callers allowed to access the containing type.
- private: accessible within the declaring type.
- protected: accessible within the type and by derived types, subject to C# access rules.
- internal: accessible within the assembly (and explicitly designated friend assemblies).

## Production relevance
A domain object should protect its invariants through constructors and methods. DTOs may intentionally expose setters or init-only properties for serialization. Do not require a complex design for every simple data carrier.

## Lesson 03 feedback
All four boxing exercises are demonstrated. Warm-up, equal capacity, repetitions and allocation deltas are a useful comparison. Note the label "before mutation" in the readonly struct example: no mutation actually occurs. Measurements were not executed in this workspace.

## Review checkpoint
Explain the distinction between a field, a property, a constructor, and a method. Why should an inventory object prevent a caller from setting its stock to a negative number?
