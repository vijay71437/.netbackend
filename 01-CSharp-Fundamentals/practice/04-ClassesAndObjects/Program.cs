using ClassesAndObjects;

Console.WriteLine("Classes and Objects - Practice");


// TODO 1: Create a Product class and independent instances.
var laptop=new Product(1,"Laptop",750m,10);
var mouse=new Product(2,"Mouse",25m,100);

laptop.Sell(3);

Console.WriteLine($"{laptop.Name} : Stock={laptop.Stock}");
Console.WriteLine($"{mouse.Name} : Stock={mouse.Stock}");
Console.WriteLine("Changing one product's stock does not effect the other product.");

// TODO 2: Initialize valid state with constructors.
try
{
    var invalidProduct= new Product(0,"",-10m,-5);
}
catch(ArgumentException ex)
{
    Console.WriteLine($"Invalid  product: {ex.GetType().Name}"); 
}
var keyboard=new Product(3,"Keyboard",50m);
Console.WriteLine($"{keyboard.Name} : Stock={keyboard.Stock},InventoryValue={keyboard.InventoryValue}"); // Stock=0
Console.WriteLine();

// TODO 3: Encapsulate stock changes and validate input.
var stockProduct=new Product(4,"Monitor",200m,5);

try
{
    stockProduct.Sell(3);
    Console.WriteLine($"After selling 3 units of {stockProduct.Name}: Stock={stockProduct.Stock}");
}
catch(Exception ex)
{
    Console.WriteLine($"Invalid stock addition: {ex.Message}");
}

try
{
    stockProduct.Sell(10);
}
catch(InvalidOperationException ex)
{
    Console.WriteLine($"Insufficient stock for {ex.Message}");
}

Console.WriteLine($"After attempting to sell 10 units of {stockProduct.Name}: Stock={stockProduct.Stock}");

try
{
    stockProduct.Sell(0);
}
catch(ArgumentException ex)
{
    Console.WriteLine($"Invalid stock quantity: {ex.Message}");
}

Console.WriteLine($"After attempting to sell 0 units of {stockProduct.Name}: Stock={stockProduct.Stock}");

var overflowProduct=new Product(5,"Printer",150m,int.MaxValue-1);

try
{
    overflowProduct.AddStock(10);
}
catch(OverflowException ex)
{
    Console.WriteLine($"Overflow error: {ex.Message}");
}
Console.WriteLine($"After attempting to add 10 units to {overflowProduct.Name}: Stock={overflowProduct.Stock}");
Console.WriteLine();
// TODO 4: Explore instance and static members, and object initializers.

var counterOne= new Counter()
{
    InstanceName = "First Request"
};

var counterTwo= new Counter()
{
    InstanceName = "Second Request"
};

Console.WriteLine($"{counterOne.InstanceName} - Instance Count: {counterOne.InstanceCount}, Static Count: {Counter.StaticCount}");
Console.WriteLine("Static mutable state is shared across all instances."+"Per-request  state should normally be instance state or dependency.");
Console.WriteLine("Object initializer set properties after the constructor, but before any other code runs.");

public class Counter
{
    public string InstanceName { get; set;} ="";
    public int InstanceCount { get; private set;} 

    public static int StaticCount { get; private set;}

    public Counter()
    {
        InstanceCount++;
        StaticCount++;
    }
}