using System;
using System.Collections.Generic;

// 1. Abstract Class: ElectronicDevice
abstract class ElectronicDevice
{
    // Private fields
    private string brand;
    private double price;

    // Public properties for encapsulation
    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public double Price
    {
        get { return price; }
        set
        {
            if (value >= 0)
                price = value;
            else
                throw new ArgumentException("Price cannot be negative.");
        }
    }

    // Constructor
    public ElectronicDevice(string brand, double price)
    {
        Brand = brand;
        Price = price;
    }

    // Abstract method
    public abstract void ShowInfo();
}