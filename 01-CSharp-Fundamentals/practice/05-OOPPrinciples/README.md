# Practice — Four OOP principles

Run using the .NET 10 SDK:
```sh
dotnet run
```

## Mini-project: Shipment delivery quotes

Design your own classes. These are requirements, not completed solutions.

1. Encapsulation: Create a Shipment with a positive weight (kg) and a status. A created shipment can be dispatched once and a dispatched shipment can be delivered once. External callers must not directly set status. Invalid transitions must fail without changing state.
2. Abstraction: Define a shared delivery option contract that takes a valid Shipment and returns a decimal quote. It should expose a service name. You may use an abstract base class for this exercise.
3. Inheritance: Implement StandardDelivery and ExpressDelivery as derived classes of DeliveryOption. Give the base class a meaningful shared property and a protected constructor. Define the quote operation as abstract or virtual and override it in both derived classes. For this exercise use fictional prices: standard = 50 + 10 per kg; express = 100 + 20 per kg. No external services are required.
4. Polymorphism: Store both delivery options in a collection typed as DeliveryOption. Iterate through the collection and print their names and quotes for the same shipment. Do not use type checks or a switch to decide which calculation to call.
5. Bonus: Add an interface for a shipment-status message sender, then use composition to send a message after a successful transition. Use console output only.

## Acceptance cases
- A shipment weighing 2 kg has quotes of 70 and 140 in the two options.
- Zero or negative weight is rejected.
- Dispatch then deliver works; delivering before dispatch is rejected.
- A shipment cannot be dispatched twice.
- Invalid transitions preserve the original state.
- Adding another delivery option does not require changing the quote loop.

Try predicting the results and write code independently. Explain why inheritance is appropriate for these delivery options and where composition would be preferable.
