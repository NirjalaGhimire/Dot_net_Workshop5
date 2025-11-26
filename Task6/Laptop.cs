using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6
{
    class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price) : base(brand, price) { }

        // Child-specific method
        public void TurnOnBattery()
        {
            Console.WriteLine("Laptop battery is now ON.");
        }

        // Override abstract method
        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop Brand: {Brand}");
            Console.WriteLine($"Price: ${Price}");
        }
    }
}
