using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem7._1P
{
    internal class Bank
    {
        private List<Account> _accounts;
        private List<Transaction> _transactions;

        public List<Transaction> Transactions { get { return _transactions; } }

        public Bank()
        {
            _accounts = new List<Account>();
            _transactions = new List<Transaction>();
        }

        // Adds an account to the bank
        public void AddAccount(Account account)
        {
            _accounts.Add(account);
        }

        // Returns the account based on the given name
        public Account GetAccount(string name)
        {
            foreach (Account account in _accounts)
            {
                if (account.Name.ToLower() == name.ToLower()) return account;
            }

            return null;
        }

        // Executes a transaction
        public void ExecuteTransaction(Transaction t)
        {
            _transactions.Add(t); // Add the transaction to the list of transactions

            t.Execute();
        }

        // Roll back a transaction
        public void RollbackTransaction(Transaction t)
        {
            t.Rollback();
        }

        // Print transaction history
        public void PrintTransactionHistory()
        {
            if (_transactions.Count == 0)
            {
                Console.WriteLine("No transaction performed yet.");
            }
            else
            {
                for (int i = 0; i < _transactions.Count; i++)
                {
                    Console.WriteLine($"\n{i + 1}.");
                    _transactions[i].Print();
                }
            }

        }
    }
}
