// Lesson 01: Value types and reference types
// Write your own code for the exercises in README.md.
// No solutions are provided.

using ValueAndReferenceTypes;

Console.WriteLine("Value and Reference Types - Practice");
int a=10;
int b=a;

b=20;

Console.WriteLine($"a: {a}, b: {b}"); // a: 10, b: 20

Employee emp1 = new Employee();
emp1.Name = "John Doe";

Employee emp2 = emp1;
emp2.Name = "Rahul Doe";

Console.WriteLine(emp1.Name); // Rahul Doe
Console.WriteLine(emp2.Name); // Rahul Doe

static void Modify(int number)
{
    number = 100;
}

int value = 50;
Modify(value);
Console.WriteLine($"Value after method call: {value}"); // Value after method call: 50

static void Modify1(Employee employee)
{
    employee.Name = "rahul";
}

Employee employee = new Employee();
employee.Name = "John Doe";
Modify1(employee);
Console.WriteLine($"Employee name after method call: {employee.Name}"); // Employee name after

// TODO: Exercise 1 - Copy a value type and change the copy.
// TODO: Exercise 2 - Share a reference, then reassign it.
// TODO: Exercise 3 - Pass values and objects to methods.
// TODO: Exercise 4 - Explore a struct that contains a reference.
