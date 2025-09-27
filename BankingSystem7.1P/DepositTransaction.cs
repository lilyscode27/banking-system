using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem7._1P
{
    internal class DepositTransaction : Transaction
    {
        private Account _account;

        public override bool Success
        {
            get { return _success; }
        }

        public DepositTransaction(Account account, decimal amount) : base(amount)
        {
            _account = account;
            _amount = amount;
        }

        // Prints the deposit transaction's details
        public override void Print()
        {
            if (this._success)
            {
                Console.WriteLine("Deposit transaction successful at time: " + DateStamp.ToString());
                Console.WriteLine("Account name: " + this._account.Name);
                Console.WriteLine("Deposit amount: " + this._amount.ToString("C"));
            }
            else
            {
                Console.WriteLine("Deposit transaction unsuccessful.");
            }
        }

        // Executes the deposit transaction and its underlying tasks
        public override void Execute()
        {
            base.Execute();

            // Perform deposit operation
            if (this._account.Deposit(this._amount))
            {
                _success = true;
            }
            else
            {
                throw new InvalidOperationException("Invalid deposit amount.");
            }
        }

        // Performs a reversal of the preceding deposit operation
        public override void Rollback()
        {
            base.Rollback();

            // Withdraw the funds back from the account
            if (!this._account.Withdraw(this._amount))
            {
                throw new InvalidOperationException("Insufficient funds.");
            }

            _reversed = true; // Mark transaction as reversed
            _dateStamp = DateTime.Now; // Set transaction's date stamp to current time
        }
    }
}
