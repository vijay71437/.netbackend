# Lesson 03 — Boxing and unboxing

## Why it exists
Value types and reference types have different representation and copying semantics. Boxing lets a value type be represented as an object or an implemented interface when a reference is needed.

## Boxing
```csharp
int number = 10;
object boxed = number; // Implicit boxing
number = 20;
Console.WriteLine(boxed); // 10
```
Boxing a non-nullable value type creates a boxed object on the managed heap containing a copy of the value. The original variable and the boxed copy are independent. The JIT may eliminate an allocation when it can preserve observable behavior.

## Unboxing
```csharp
object boxed = 10;
int number = (int)boxed; // Explicit unboxing
```
Unboxing checks that the reference contains the compatible boxed value type and extracts the value (typically a copy). It is not a numeric conversion.

```csharp
object boxed = 10; // boxed Int32
// long invalid = (long)boxed; // InvalidCastException at runtime
long valid = (long)(int)boxed; // unbox int, then widen to long
```
Unboxing null to a non-nullable value type throws NullReferenceException. An incompatible boxed type throws InvalidCastException.

## Nullable special case
```csharp
int? present = 42;
object? boxedPresent = present; // Boxed int, not boxed Nullable<int>
int? absent = null;
object? boxedAbsent = absent; // null
```
A boxed underlying T can be unboxed to T or T?. Unboxing null to a nullable value type produces null.

## Production example
Legacy System.Collections.ArrayList stores objects. Adding integers boxes them, and retrieving an int requires unboxing. List<int> stores int elements directly, avoids boxing on these operations, and provides compile-time type safety. Generics do not universally eliminate boxing: explicitly converting a generic value to object or certain interface conversions can still box.

Other examples: storing a struct in an interface variable and passing value-type arguments to APIs taking object. Modern overloads, generics, constrained calls and interpolated-string handlers can sometimes avoid boxing; inspect or measure the concrete code.

## Performance
Boxing can add allocation pressure and copying; unboxing performs type checks. Repeated boxing in hot paths can contribute to GC overhead. Benchmark representative workloads, warm up, and compare current-thread allocation deltas for synchronous tests. Avoid assuming all casts or interpolated strings cause boxing.

## Key distinctions
- Boxing: value type -> object/interface reference.
- Unboxing: boxed value -> compatible value type.
- Numeric conversion: int -> long, for example, with no boxing required.
- Reference conversion: string -> object, for example, does not box because string is already a reference type.

## Lesson 02 review
Your nested method calls, returned Employee, reference retention and allocation measurement are correct by inspection. The measured interval includes Employee allocations and generated name strings, but excludes the array allocated before measuring. Add warm-up and repeat measurements; no execution or debugger session was verified.
