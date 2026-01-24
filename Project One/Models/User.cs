using System;
using System.Collections.Generic;
using System.Text;

namespace Project_One.Models
{
    public class User
    {
        public string Name { get; } = "Chakveta";           // can make settable later
        public int Pin { get; internal set; } = 123;
        public decimal Balance { get; set; } = 10000m;

        // You can add more later: List<string> Transactions, etc.

        public User() { }  // default constructor

        public User(int pin, decimal initialBalance)
        {
            Pin = pin;
            Balance = initialBalance;
        }

        public bool CheckPin(int enteredPin)
        {
            return enteredPin == Pin;
        }

        public bool ChangePin(int oldPin, int newPin)
        {
            if (CheckPin(oldPin))
            {
                Pin = newPin;
                return true;
            }
            return false;
        }
    }
}
