# Learning Progress

Modules are marked complete only after their lessons and assessments are reviewed.

| Module | Status | Evidence / link | Weak areas |
|---|---|---|---|
| [C# Fundamentals](01-CSharp-Fundamentals/) | In progress | [Lesson 01](01-CSharp-Fundamentals/practice/01-ValueAndReferenceTypes/), [Lesson 02](01-CSharp-Fundamentals/practice/02-StackHeapAndMemoryManagement/), [Lesson 03](01-CSharp-Fundamentals/practice/03-BoxingAndUnboxing/), [Lesson 04](01-CSharp-Fundamentals/practice/04-ClassesAndObjects/) | Lesson 01 remaining cases; independent validation and success-path tests |
| [Advanced C#](02-Advanced-CSharp/) | Pending | — | — |
| [ASP.NET Core Web API](03-ASPNET-Core-WebAPI/) | Pending | — | — |
| [SQL Server and PostgreSQL](04-Databases/) | Pending | — | — |
| [Entity Framework Core](05-Entity-Framework-Core/) | Pending | — | — |
| [SOLID and Design Patterns](06-SOLID-and-Design-Patterns/) | Pending | — | — |
| [Clean Architecture](07-Clean-Architecture/) | Pending | — | — |
| [CQRS and MediatR](08-CQRS-and-MediatR/) | Pending | — | — |
| [Authentication and Authorization](09-Authentication-and-Authorization/) | Pending | — | — |
| [Redis and Caching](10-Redis-and-Caching/) | Pending | — | — |
| [RabbitMQ and Kafka](11-RabbitMQ-and-Kafka/) | Pending | — | — |
| [Microservices](12-Microservices/) | Pending | — | — |
| [Docker and Kubernetes](13-Docker-and-Kubernetes/) | Pending | — | — |
| [AWS and Azure](14-AWS-and-Azure/) | Pending | — | — |
| [Unit and Integration Testing](15-Testing/) | Pending | — | — |
| [Low-Level and High-Level System Design](16-System-Design/) | Pending | — | — |
| [Data Structures and Algorithms (Java)](17-DSA-Java/) | Pending | — | — |
| [Production-grade Backend Capstone](18-Capstone-Project/) | Pending | — | — |
| [Interview Preparation](19-Interview-Preparation/) | Pending | — | — |

## Study session log

| Date | Concept | Exercise | Review notes | Next step |
|---|---|---|---|---|
| 2026-12-24 | Value/reference types | Submitted; partially complete | Integer copy, shared object mutation and value parameter are correct by inspection. Reassignment, object parameter and struct-copy exercises not demonstrated. | Stack, heap and memory management; revisit remaining Lesson 01 exercises. |
| 2026-12-24 | Stack, heap and GC | Submitted; four exercises demonstrated | Nested method tracing, returned object mutation, allocation delta and retained collection references are correct by inspection. Measurement excludes array creation and includes employee objects and interpolated names; add warm-up and repeat for comparison. Debugger observation not verified. | Boxing and unboxing |
| 2026-12-25 | Boxing and unboxing | Submitted; four exercises demonstrated | Correct value copy, exception handling, nullable and interface boxing; fair equal-capacity comparison with warm-up and repetitions. Minor label says before mutation although readonly struct is never mutated. Static review only. | Classes and objects |
| 2026-12-25 | Classes and objects | Submitted; implementation reviewed | Product protects stock, validates constructor, delegates overload, prevents integer overflow, and demonstrates static/instance state. Add separate invalid-constructor checks and successful AddStock/negative quantity tests; narrow broad catches and correct diagnostic messages. Static review only. | Four OOP principles |

## Phase assessment

Record practical assessment results, debugging exercises, interview readiness and next steps at the end of each phase. Track DSA solutions and capstone milestones separately in their respective folders.
