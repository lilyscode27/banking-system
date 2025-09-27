using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem7._1P
{
    internal class WithdrawTransaction : Transaction
    {
        private Account _account;

        public override bool Success
        {
            get { return _success; }
        }

        public WithdrawTransaction(Account account, decimal amount) : base(amount) 
        {
            _account = account;
            _amount = amount;
        }

        // Prints the withdraw transaction's details
        public override void Print()
        {
            if (this._success)
            {
                Console.WriteLine("Withdraw transaction successful at time: " + DateStamp.ToString());
                Console.WriteLine("Account name: " + this._account.Name);
                Console.WriteLine("Withdrawal amount: " + this._amount.ToString("C"));
            }
            else
            {
                Console.WriteLine("Withdraw transaction unsuccessful.");
            }
        }

        // Executes the withdraw transaction and its underlying tasks
        public override void Execute()
        {
            base.Execute();

            // Perform withdraw operation
            if (this._account.Withdraw(this._amount))
            {
                _success = true;
            }
            else
            {
                throw new InvalidOperationException("Invalid withdrawal amount.");
            }
        }

        // Performs a reversal of the preceding withdraw operation
        public override void Rollback()
        {
            base.Rollback();

            // Deposit the funds back into the account
            this._account.Deposit(this._amount);

            _reversed = true; // Mark transaction as reversed
            _dateStamp = DateTime.Now; // Set transaction's date stamp to current time
        }
    }
}
