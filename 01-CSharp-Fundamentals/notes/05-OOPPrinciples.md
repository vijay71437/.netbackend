# Lesson 05 — Four OOP principles

Object-oriented programming models state and behavior together and helps create understandable, changeable code. The four classic principles complement each other.

## 1. Encapsulation
Protect state and expose operations that preserve business rules. Encapsulation is not just making every field private; it is defining an appropriate public boundary.

```csharp
public class Door
{
    public bool IsOpen { get; private set; }
    public void Open() => IsOpen = true;
    public void Close() => IsOpen = false;
}
```

In backend systems, a domain entity controls state transitions instead of allowing arbitrary assignments. Your Product.Sell() method is already an example.

## 2. Abstraction
Expose what a caller needs, hide how that behavior is implemented. An interface or abstract class can express a contract; a regular class also provides abstraction through its public API.

```csharp
public interface IMessageSender
{
    void Send(string message);
}
```

A caller can depend on this contract without knowing how a specific sender delivers the message.

## 3. Inheritance
A derived class can reuse and extend behavior from one base class. In C#, a class can implement multiple interfaces but can inherit only one direct class. Use inheritance for a genuine is-a relationship and preserve the base contract. Constructors are not inherited; derived constructors can call base(...). Prefer composition when you merely need another object's behavior.

```csharp
public abstract class Document
{
    public string Title { get; }
    protected Document(string title) => Title = title;
    public abstract string Describe();
}

public sealed class Invoice : Document
{
    public Invoice(string title) : base(title) { }
    public override string Describe() => $"Invoice: {Title}";
}

public sealed class Contract : Document
{
    public Contract(string title) : base(title) { }
    public override string Describe() => $"Contract: {Title}";
}
```

## 4. Polymorphism
Different implementations can be used through the same base type or interface. Runtime dispatch chooses the actual object's override or interface implementation.

```csharp
Document[] documents = { new Invoice("March"), new Contract("Vendor") };
foreach (Document document in documents)
    Console.WriteLine(document.Describe());
```

The caller uses Document, yet the implementation differs per object. Overloading is compile-time overload resolution for different parameter lists; overriding is runtime dispatch for virtual or abstract members. A nonvirtual method hidden with new is not an override and its selection depends on the static type.

## Production relevance
- Encapsulation: orders enforce their valid status transitions.
- Abstraction: business services depend on notification or storage contracts.
- Inheritance: specialized objects share a genuine general contract.
- Polymorphism: a service can use different implementations without type-specific branches.

Avoid inheritance solely to share utility code; composition and dependency injection are often simpler. Interfaces and abstract classes will be revisited in depth in Lesson 06.

## Lesson 04 review
Your Product implementation is a good example of encapsulation: private Stock setter, constructor validation, checked limit before addition, and safe selling. Independently test every invalid constructor parameter (one combined invalid case stops at the first validation), successful AddStock, and negative quantities. Prefer specific exception catches and matching diagnostic messages. The submitted code was reviewed statically, not executed.
