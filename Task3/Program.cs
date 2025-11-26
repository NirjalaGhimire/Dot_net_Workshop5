using System;

namespace Task3
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create Printer object
            Printer myPrinter = new Printer();

            // Call all overloaded methods
            myPrinter.Print("Hello, World!");    // Print string
            myPrinter.Print(2025);               // Print integer
            myPrinter.Print("Repeat this", 3);   // Print message multiple times
        }
    }
}
