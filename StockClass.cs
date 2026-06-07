using System;

public class Stock
{
    // Automatic properties
    public decimal CurrentPrice { get; set; }
    public decimal SharesOwned { get; set; }

    // Calculated read-only property
    public decimal Worth
    {
        get
        {
            return CurrentPrice * SharesOwned;
        }
    }

    public void DisplayStock()
    {
        Console.WriteLine("Current Stock Price: $" + CurrentPrice);
        Console.WriteLine("Shares Owned: " + SharesOwned);
        Console.WriteLine("Total Worth: $" + Worth);
    }
}

class Program
{
    static void Main()
    {
        // Creating an instance of the Stock class
        Stock myStock = new Stock
        {
            CurrentPrice = 75.50M,
            SharesOwned = 20
        };

        myStock.DisplayStock();
    }
}
