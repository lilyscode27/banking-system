using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem7._1P
{
    public abstract class Transaction
    {
        protected decimal _amount;
        protected bool _success;
        private bool _executed;
        protected bool _reversed;
        protected DateTime _dateStamp;

        public abstract bool Success { get; }
        public bool Executed { get { return _executed; } }
        public bool Reversed { get { return _reversed; } }
        public DateTime DateStamp { get { return _dateStamp; } }

        public Transaction(decimal amount)
        {
            _amount = amount;
        }

        public abstract void Print();
        public virtual void Execute()
        {
            // Checks if the transaction has already been attempted
            if (Executed)
            {
                throw new InvalidOperationException("Transaction already attempted.");
            }

            this._executed = true; // Mark transaction as executed
            this._dateStamp = DateTime.Now; // Set transaction's date stamp to current time

        }

        public virtual void Rollback()
        {
            // Checks if the transaction was successful
            if (!Success)
            {
                throw new InvalidOperationException("The original transaction operation not yet finalized.");
            }

            // Checks if the transaction has already been reversed
            if (Reversed)
            {
                throw new InvalidOperationException("Reversal of the preceding transaction operation already attempted.");
            }

        }
    }
}
