using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Task1
{
    internal class BankAccount
    {
        private string accountNumber;
        private double balance;

        // Constructor sets account number and initial balance
        public BankAccount(string accNumber, double initialBalance)
        {
            accountNumber = accNumber;
            Balance = initialBalance; // Use property to enforce validation
        }

        // Read-only account number
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        // Balance with private set and validation
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value > 0)
                {
                    balance = value;
                }
                else
                {
                    throw new ArgumentException("Balance must be greater than 0.");
                }
            }
        }

        // Deposit method
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited {amount:C}. New balance: {balance:C}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be greater than 0.");
            }
        }

        // Withdraw method
        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrew {amount:C}. Remaining balance: {balance:C}");
            }
            else
            {
                Console.WriteLine("Invalid withdrawal amount. Check balance and try again.");
            }
        }
    }
}
