using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    public class BankAccount
    {
        private int accountNumber;
        private double balance;

        public int AccountNumber
        {
            get { return accountNumber; }
            set { accountNumber = value; }
        }

        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value >= 0)
                    balance = value;
            }
        }

        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid deposit");
                return;
            }

            Balance += amount;
            Console.WriteLine($"Balance: {Balance}");
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0 || amount > Balance)
            {
                Console.WriteLine("Invalid withdrawal");
                return;
            }

            Balance -= amount;
            Console.WriteLine($"Balance: {Balance}");
        }
    }
}
