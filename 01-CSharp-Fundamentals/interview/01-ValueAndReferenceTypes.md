# Lesson 01 — Interview practice

Try answering aloud before looking back at the notes.

## Basic
1. What is a value type? Give three examples.
2. What is a reference type? Give three examples.
3. What is copied when a value-type variable is assigned to another variable?
4. What is copied when a reference-type variable is assigned?
5. Why is string a reference type even though its contents cannot be mutated?

## Intermediate
1. Are value types always allocated on the stack? Explain with a class field.
2. Why can a method mutate an object but fail to reassign the caller's variable?
3. What is the difference between mutation and reassignment?
4. What changes when a parameter uses ref?
5. Does copying a struct make deep copies of its reference-type fields?

## Advanced and scenario-based
1. A shared mutable DTO is modified by a helper method and another caller observes the change. Explain why and propose a design that avoids unintended mutation.
2. Compare a class containing a mutable list with a struct containing a mutable list when copied. What is shared?
3. What are the trade-offs of copying large structs versus references?
4. How would you debug a bug where two variables unexpectedly refer to one instance?

## Predict the output

```csharp
int x = 5;
int y = x;
y = 15;
Console.WriteLine(x);
```

```csharp
int[] a = { 10, 20 };
int[] b = a;
b[0] = 99;
Console.WriteLine(a[0]);
```

## Review log

- Learner answers:
- Feedback:
- Topics to revisit:
