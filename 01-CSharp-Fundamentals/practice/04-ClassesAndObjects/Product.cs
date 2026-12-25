using System;

namespace ClassesAndObjects;

public sealed class Product
{
    public int Id {get; }
    
    public string Name {get;}

    public decimal Price { get;}

    public int Stock {get ; private set; }

    public decimal InventoryValue => Price * Stock;

    public Product(int id,string name,decimal price,int stock)
    {
        if(id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id),"Id must be positive.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be blank.",nameof(name));
        }
        if(price< 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price),"Price cannot be negative.");
        }
        if(stock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stock),"Stock cannot be negative.");
        }

        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
    }

    public Product(int id,string name,decimal price): this(id,name,price,0){}

    public void AddStock(int quantity)
    {
        if(quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity),"Quantity must be positive.");
        }
        if(Stock > int.MaxValue - quantity)
        {
            throw new OverflowException("Adding this quantity would exceed the maximum stock limit.");
        }
        Stock += quantity;
    }

    public void Sell(int quantity)
    {
        if(quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity),"Quantity must be positive.");
        }
        if(quantity > Stock)
        {
            throw new InvalidOperationException("Not enough stock to sell the requested quantity.");
        }
        Stock -= quantity;
    }


}
