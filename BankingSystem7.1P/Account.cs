using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem7._1P
{
    public class Account
    {
        private decimal _balance;
        private String _name;

        public String Name
        {
            get { return _name; }
        }

        public Account(String name, decimal balance)
        {
            this._name = name;
            this._balance = balance;
        }

        public bool Deposit(decimal amount)
        {
            if (amount > 0)
            {
                this._balance += amount;
                return true;
            }
            return false;

        }

        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && this._balance - amount >= 0)
            {
                this._balance -= amount;
                return true;
            }
            return false;
        }

        public void Print()
        {
            Console.WriteLine("Name: " + this._name);
            Console.WriteLine("Balance: " + this._balance.ToString("C"));
        }
    }
}
