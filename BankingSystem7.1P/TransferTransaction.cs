using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem7._1P
{
    internal class TransferTransaction : Transaction
    {
        private Account _fromAccount;
        private Account _toAccount;
        private DepositTransaction _deposit;
        private WithdrawTransaction _withdraw;


        public override bool Success
        {
            get
            { return _deposit.Success && _withdraw.Success; }
        }

        public TransferTransaction(Account fromAccount, Account toAccount, decimal amount) : base(amount)
        {
            this._fromAccount = fromAccount;
            this._toAccount = toAccount;
            this._amount = amount;
            this._deposit = new DepositTransaction(toAccount, amount);
            this._withdraw = new WithdrawTransaction(fromAccount, amount);
        }

        // Prints the transfer transation's details
        public override void Print()
        {
            if (this.Success)
            {
                Console.WriteLine("Transferred " + this._amount.ToString("C") + " from "
                    + _fromAccount.Name + "'s account to " + _toAccount.Name + "'s account at time: " + DateStamp.ToString());
                this._deposit.Print();
                this._withdraw.Print();
            }
            else
            {
                Console.WriteLine("Transfer transaction unsuccessful.");
            }
        }

        // Executes the transfer transaction and its underlying tasks
        public override void Execute()
        {
            base.Execute();

            // Performs transfer operation
            this._withdraw.Execute();
            this._deposit.Execute();
        }

        // Performs a reversal of the preceding transfer operation
        public override void Rollback()
        {
            base.Rollback();

            // Withdraw the funds from the _toAccount and deposit it back to the _fromAccount
            this._deposit.Rollback();
            this._withdraw.Rollback();

            _reversed = true; // Mark transaction as reversed
            _dateStamp = DateTime.Now; // Set transaction's date stamp to current time
        }
    }
}
