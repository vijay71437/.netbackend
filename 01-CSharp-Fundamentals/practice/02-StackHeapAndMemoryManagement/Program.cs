using StackHeapAndMemoryManagement;

Console.WriteLine("Stack, Heap and Memory Management - Practice");


Employee emp1 = new Employee
{
    Id = 1,
    Name = "John Doe"
};



Outer();

static void Outer()
{
    Console.WriteLine("Enter Outer");
    Middle();
    Console.WriteLine("Exit Outer");
}

static void Middle()
{
    Console.WriteLine("  Enter Middle");
    Inner();
    Console.WriteLine("  Exit Middle");
}

static void Inner()
{
    Console.WriteLine("    Enter Inner");
    Console.WriteLine("    Exit Inner");
}

// TODO 2: Return an Employee object and modify it in the caller.

Employee emp=createEmployee();
Console.WriteLine("before modification: "+emp.Name);
emp.Name="Rahul Doe";
Console.WriteLine("after modification: "+emp.Name);

static Employee createEmployee() => new Employee { Id = 2, Name = "Jane Doe" };


// TODO 3: Measure allocations of a small synchronous workload.
var employees=new Employee[1000];
var bytesBefore=GC.GetAllocatedBytesForCurrentThread();
for(int i = 0; i < employees.Length; i++)
{
    employees[i] = new Employee { Id = i, Name = $"Employee {i}" };
}
var bytesAfter=GC.GetAllocatedBytesForCurrentThread();
GC.KeepAlive(employees);
Console.WriteLine($"Bytes allocated for creating {employees.Length} employees: {bytesAfter-bytesBefore} bytes");

var retainedEmployees = new List<Employee>(1) { emp1 };
emp1 = emp;
Console.WriteLine($"After reassignment, emp1 refers to {emp1.Name}.");
Console.WriteLine($"The list still retains {retainedEmployees[0].Name}.");
retainedEmployees.Clear();
