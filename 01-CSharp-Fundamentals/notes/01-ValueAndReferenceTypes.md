# Lesson 01 — Value types and reference types

## The mental model

- A value-type variable contains its value. Assignment copies the value (including any reference fields within a struct).
- A reference-type variable contains a reference to an object, or null where allowed. Assignment copies the reference, not the object.
- Value types include int, bool, decimal, enums and structs. Reference types include classes, arrays, strings, delegates and interfaces. A string is an immutable reference type.

## Assignment and mutation

```csharp
int a = 10;
int b = a;
b = 20;
// a is still 10
```

```csharp
var first = new Employee { Name = "Vijay" };
var second = first;
second.Name = "Rahul";
// Both variables refer to the same Employee.
second = new Employee { Name = "Sam" };
// first still refers to the original Employee.
```

## Passing arguments

Arguments are passed by value by default. For a reference type, the copied argument is a reference to the same object. A method can therefore mutate the object, but reassigning its parameter does not reassign the caller's variable. Use ref only when the caller's variable itself must be passed by reference.

## Stack, heap and runtime

Do not say value types always live on the stack. A value-type field of a class is stored inline in that object; array elements of a value type are stored inline in the array. Managed objects generally reside on the managed heap, while local storage can be registers, stack slots or lifted fields, depending on the runtime and JIT. Storage location is not the defining difference.

A struct copy is not a deep copy of any referenced objects it contains. Boxing is another situation in which a value type can be stored inside a managed object; we will study it separately.

## Production relevance

- Avoid unintended mutations when multiple services or callers share a mutable object.
- Choose class or struct according to semantics, not a simplistic stack-versus-heap rule.
- Be cautious with mutable structs and copying references.
- Prefer immutable data where sharing is intentional.

## Review checkpoint

Explain the difference between mutating a referenced object and reassigning a reference variable. Then explain why a class's int field can be on the heap.
