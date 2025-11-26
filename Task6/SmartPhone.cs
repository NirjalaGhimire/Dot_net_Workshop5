using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6
{
    class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, double price) : base(brand, price) { }

        // Child-specific method
        public void EnableCamera()
        {
            Console.WriteLine("Smartphone camera is enabled.");
        }

        // Override abstract method
        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone Brand: {Brand}");
            Console.WriteLine($"Price: ${Price}");
        }
    }
}
