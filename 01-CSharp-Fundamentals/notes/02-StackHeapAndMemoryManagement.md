# Lesson 02 — Stack, heap and memory management

## Call stack
Each thread has a call stack. A method call has an execution frame (conceptually: return information, local storage and saved machine state). The JIT can inline methods and keep locals in registers rather than allocate explicit stack slots.

```csharp
static void A()
{
    int x = 10;
    B();
}
static void B()
{
    int y = 20;
}
```

While B is executing, A is awaiting its return. After B returns, execution resumes in A. This is last-in, first-out (LIFO). Recursion without a valid stopping condition can exhaust the stack.

## Managed heap
Objects created as reference types generally live on the managed heap. A reference can outlive the method that created the object if the object remains reachable. A value-type field of an object is stored inline in that object's storage; a reference-type field contains a reference. Stack and heap describe storage, while value/reference type describes copying semantics.

```csharp
static Employee CreateEmployee()
{
    var employee = new Employee { Name = "Vijay" };
    return employee;
}
```

The caller receives the reference and can use the object after CreateEmployee returns.

## Garbage collection
The GC finds reachable managed objects starting from roots, such as live references in thread stacks/registers, static fields and runtime handles. Unreachable objects are eligible for reclamation. Eligibility does not imply immediate collection. .NET uses generations 0, 1 and 2 to optimize for objects with different lifetimes; survivors may be promoted. Large objects are generally collected with generation 2. The GC may compact managed heap regions and update references; not all objects or regions are moved.

## Production memory issues
- A long-lived static collection or cache that keeps references to unused data can cause managed memory growth.
- Repeated allocations may create GC pressure and increase latency.
- File streams, database connections and other resources should be disposed deterministically (usually via using/await using); GC is not a substitute for disposal.
- Do not routinely force GC. Observe actual allocation and GC behavior with tooling before optimizing.

## Useful diagnostics
- GC.GetAllocatedBytesForCurrentThread(): cumulative managed allocation by the calling thread; compare before/after a small synchronous workload. Include warm-up and repeat; it is not retained heap size.
- GC.GetTotalMemory(false): approximate managed memory in use, not total process memory.
- GC.CollectionCount(generation): number of collections for a generation; not a guarantee about any one object.
- Debugger call stack: step into methods and inspect execution frames.

## Lesson 01 feedback
The submitted code demonstrates integer copy, shared reference mutation and passing an integer by value correctly by inspection. Still practice reassigning an object reference, mutating/reassigning an object parameter, and copying a struct containing a list.
