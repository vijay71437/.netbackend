using System.Collections;

Console.WriteLine("Boxing and Unboxing - Practice");

// TODO 1: Box an integer, modify the original and unbox the copy.
Console.WriteLine("\n1. Boxing copies the value:");
int number = 10;
object boxedNumber = number;
number = 50;
int unboxedNumber = (int)boxedNumber;

Console.WriteLine($"Original after modification: {number}");
Console.WriteLine($"Boxed/unboxed copy: {unboxedNumber}");
Console.WriteLine("Boxing copied the value 10 into a new heap object; changing number does not change that object.");

// TODO 2: Explore incompatible unboxing and numeric conversion.
Console.WriteLine("\n2. Unboxing and numeric conversion:");
object boxedInteger = 42;

try
{
    long incompatible = (long)boxedInteger;
    Console.WriteLine(incompatible);
}
catch (InvalidCastException exception)
{
    Console.WriteLine($"Unboxing int as long throws {exception.GetType().Name}.");
}

int correctlyUnboxed = (int)boxedInteger;
long widened = correctlyUnboxed;
Console.WriteLine($"Correct unboxing and widening: int {correctlyUnboxed} -> long {widened}");

object? nullReference = null;
try
{
    int unboxedNull = (int)nullReference!;
    Console.WriteLine(unboxedNull);
}
catch (NullReferenceException exception)
{
    Console.WriteLine($"Unboxing null as int throws {exception.GetType().Name}.");
}

// TODO 3: Compare allocations of ArrayList and List<int>.
Console.WriteLine("\n3. Collection allocation comparison:");
const int itemCount = 100_000;
const int repetitions = 3;

// Warm up JIT and generated code before measuring.
MeasureArrayList(itemCount);
MeasureGenericList(itemCount);

double arrayListAverage = 0;
double genericListAverage = 0;

for (int repetition = 0; repetition < repetitions; repetition++)
{
    long arrayListBefore = GC.GetAllocatedBytesForCurrentThread();
    ArrayList arrayList = MeasureArrayList(itemCount);
    long arrayListDelta = GC.GetAllocatedBytesForCurrentThread() - arrayListBefore;

    long genericListBefore = GC.GetAllocatedBytesForCurrentThread();
    List<int> genericList = MeasureGenericList(itemCount);
    long genericListDelta = GC.GetAllocatedBytesForCurrentThread() - genericListBefore;

    arrayListAverage += arrayListDelta;
    genericListAverage += genericListDelta;

    // Keeping the collections observable prevents an optimizer or debugger from
    // making it unclear what work occurred.
    Console.WriteLine(
        $"Run {repetition + 1}: ArrayList={arrayListDelta:N0} bytes " +
        $"(count {arrayList.Count}); List<int>={genericListDelta:N0} bytes " +
        $"(count {genericList.Count})");
}

Console.WriteLine($"ArrayList average: {arrayListAverage / repetitions:N0} bytes");
Console.WriteLine($"List<int> average: {genericListAverage / repetitions:N0} bytes");
Console.WriteLine("ArrayList boxes each int, while List<int> stores values directly, so ArrayList generally allocates more.");

// TODO 4: Explore nullable boxing and struct-to-interface conversion.
Console.WriteLine("\n4. Nullable and struct boxing:");
int? nullableWithValue = 123;
int? nullableWithoutValue = null;

object? boxedNullableWithValue = nullableWithValue;
object? boxedNullableWithoutValue = nullableWithoutValue;

Console.WriteLine(
    boxedNullableWithValue is null
        ? "Nullable with value unexpectedly boxed as null."
        : $"Nullable with value has runtime type {boxedNullableWithValue.GetType().Name}");
Console.WriteLine(
    boxedNullableWithoutValue is null
        ? "Nullable without value boxes to null."
        : $"Nullable without value has runtime type {boxedNullableWithoutValue.GetType().Name}");

int? unboxedNullableWithValue = (int?)boxedNullableWithValue;
int? unboxedNullableWithoutValue = (int?)boxedNullableWithoutValue;
Console.WriteLine($"Unboxed values: {unboxedNullableWithValue}, {(unboxedNullableWithoutValue?.ToString() ?? "null")}");

NumberStruct originalStruct = new NumberStruct(7);
INumber interfaceReference = originalStruct;

Console.WriteLine($"Struct before mutation: {originalStruct.GetValue()}");
Console.WriteLine($"Struct boxed into interface: {interfaceReference.GetValue()}");
Console.WriteLine("The struct-to-interface assignment copies the struct into a boxed heap object.");
Console.WriteLine("Reading through the interface does not mutate the original struct variable.");

static ArrayList MeasureArrayList(int itemCount)
{
    var values = new ArrayList(itemCount);
    for (int value = 0; value < itemCount; value++)
    {
        values.Add(value);
    }

    return values;
}

static List<int> MeasureGenericList(int itemCount)
{
    var values = new List<int>(itemCount);
    for (int value = 0; value < itemCount; value++)
    {
        values.Add(value);
    }

    return values;
}

interface INumber
{
    int GetValue();
}

readonly struct NumberStruct(int value) : INumber
{
    private readonly int _value = value;

    public int GetValue() => _value;
}
