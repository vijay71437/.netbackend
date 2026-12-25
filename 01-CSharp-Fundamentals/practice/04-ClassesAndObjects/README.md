# Practice — Classes and objects

Run using the .NET 10 SDK:
```sh
dotnet run
```

Build the classes yourself; no exercise solutions are included.

## Mini-project: Inventory product

1. Create Product.cs with a Product class containing Id, Name, Price and Stock. Create two separate objects, change one and print each object's state. Explain which state belongs to each instance.
2. Add a parameterized constructor and validate that name is nonblank, price and stock are nonnegative, and id is positive. Add a second overload that delegates to the first with an initial stock of zero. Test invalid construction.
3. Prevent external calls from arbitrarily setting Stock. Implement AddStock(int quantity) and Sell(int quantity). Reject nonpositive quantities, prevent stock from becoming negative, and account for integer overflow. Test successful sales, insufficient stock and negative quantity. Choose meaningful exception types and document the behavior.
4. Add a computed property for inventory value. In a separate small class, experiment with an instance field, a static field, and an object initializer. Explain why global mutable static state is generally unsuitable for concurrent per-request data.

## Acceptance cases
- A valid product can be created.
- Invalid construction fails with a meaningful exception.
- Changing one product's stock does not change the other.
- Selling more than available fails without changing state.
- Nonpositive quantities fail without changing state.
- An overflow on stock addition fails without corrupting state.

Try each case before asking for hints. Write the output and your observations in comments.
