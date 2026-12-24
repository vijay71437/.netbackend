# Lesson 02 — Interview questions

## Basic
1. What is a call stack and how does it operate?
2. What is the managed heap?
3. What happens to a method's execution frame when it returns?
4. Can a managed object outlive the method that creates it? Why?
5. What causes stack overflow?

## Intermediate
1. What is a GC root?
2. When does an object become eligible for garbage collection?
3. Explain generations 0, 1 and 2.
4. Is a value type always stored on the stack?
5. Why is IDisposable needed when .NET already has GC?

## Advanced / scenarios
1. Why does a static dictionary holding obsolete entries cause managed memory growth?
2. An API allocates many temporary objects on each request. What metrics and tools would you check first?
3. Explain why GC.GetAllocatedBytesForCurrentThread and GC.GetTotalMemory(false) measure different things.
4. What can happen to an object when the last reference becomes unreachable? Why is collection timing nondeterministic?
5. A service holds unmanaged resources. How can you ensure resources are released on success and exception paths?

## Answer log
- Learner answers:
- Feedback:
- Next review:
