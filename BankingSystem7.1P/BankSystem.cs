using System.Security.Principal;

namespace BankingSystem7._1P
{
    enum MenuOption
    {
        AddAccount,
        Withdraw,
        Deposit,
        Transfer,
        Print,
        Rollback,
        Quit
    }
    internal class BankSystem
    {
        
        // Reads the user's choice from the menu and returns the corresponding MenuOption
        static MenuOption ReadUserOption()
        {
            int choice;

            do
            {
                try
                {
                    // Display the menu options
                    Console.WriteLine("\nMenu:");
                    Console.WriteLine("1. Add account");
                    Console.WriteLine("2. Withdraw");
                    Console.WriteLine("3. Deposit");
                    Console.WriteLine("4. Transfer between accounts");
                    Console.WriteLine("5. Print account's information");
                    Console.WriteLine("6. Print transaction history");
                    Console.WriteLine("7. Quit");

                    Console.Write("Enter your choice: ");
                    choice = Convert.ToInt32(Console.ReadLine());

                    // Validate the choice
                    if (choice < 1 || choice > 7)
                    {
                        Console.WriteLine("Error: Please enter a number between 1 and 7.");
                    }
                    else
                    {
                        return (MenuOption)(choice - 1);
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Please enter a valid number.");
                }

            } while (true);
        }

        // Adds a new account to the bank
        static void AddAccount(Bank bank)
        {
            // Prompt the user for account's name and starting balance
            string name;
            decimal balance = 0;
            Console.Write("Enter account's name: ");
            name = Console.ReadLine();

            while (balance <= 0)
            {
                try
                {
                    Console.Write("Enter account's starting balance: ");
                    balance = Convert.ToDecimal(Console.ReadLine());
                    if (balance <= 0)
                    {
                        Console.WriteLine("Error: Balance must greater than 0.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Please enter a valid number.");
                }
            }

            // Add the account to the bank
            bank.AddAccount(new Account(name, balance));
            Console.WriteLine("Account added succesfully.");
        }

        // Searches an account in the bank based on account's name
        private static Account FindAccount(Bank bank)
        {
            // Prompt the user for the account's name to search
            string name;
            Console.Write("Enter account's name: ");
            name = Console.ReadLine();

            // Find the account
            Account account = bank.GetAccount(name);

            // Check if a matching account can be found
            if (account == null)
            {
                Console.WriteLine("Error: No matching account found.");
            }

            return account;
        }

        // Performs a deposit operation on the given account
        static void DoDeposit(Bank bank)
        {
            // Search the account to perform the deposit on
            Account account = FindAccount(bank);
            if (account == null) { return; }

            decimal amount;
            try
            {
                // Prompt the user for the deposit amount
                Console.Write("Enter the amount for the deposit: ");
                amount = Convert.ToDecimal(Console.ReadLine());

                // Create a DepositTransaction and execute it
                DepositTransaction dt = new DepositTransaction(account, amount);
                bank.ExecuteTransaction(dt);
                dt.Print();
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }

        // Performs a withdraw operation on the given account
        static void DoWithdraw(Bank bank)
        {
            // Search the account to perform the withdrawal on
            Account account = FindAccount(bank);
            if (account == null) { return; }

            decimal amount;
            try
            {
                // Prompt the user for the withdrawal amount
                Console.Write("Enter the amount for the withdrawal: ");
                amount = Convert.ToDecimal(Console.ReadLine());

                // Create a WithdrawTransaction and execute it
                WithdrawTransaction wd = new WithdrawTransaction(account, amount);
                bank.ExecuteTransaction(wd);
                wd.Print();
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }

        // Performs a transfer operation between two accounts
        static void DoTransfer(Bank bank)
        {
            // Search the account to credit
            Console.WriteLine("Search account to credit: ");
            Account fromAccount = FindAccount(bank);
            if (fromAccount == null) { return; }

            // Search the acocunt to debit
            Console.WriteLine("Search account to debit: ");
            Account toAccount = FindAccount(bank);
            if (toAccount == null) { return; }

            decimal amount;

            try
            {
                // Prompt the user for the transfer amount
                Console.Write("Enter the amount for the transfer: ");
                amount = Convert.ToDecimal(Console.ReadLine());

                // Create a TransferTransaction and execute it
                TransferTransaction tt = new TransferTransaction(fromAccount, toAccount, amount);
                bank.ExecuteTransaction(tt);
                tt.Print();
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }

        // Prints the account's information
        static void DoPrint(Bank bank)
        {
            // Search the account to print information
            Account account = FindAccount(bank);
            if (account == null) { return; }

            account.Print();
        }

        // Prints the transaction history
        static void DoRollback(Bank bank)
        {
            bank.PrintTransactionHistory();

            int index;

            do
            {
                try
                {
                    // Ask the user if they want to rollback a specific transaction
                    Console.WriteLine("\nEnter transaction number to rollback or enter -1 to exit operation:");

                    Console.Write("Enter your choice: ");
                    index = Convert.ToInt32(Console.ReadLine());

                    // Validate the index
                    if (index == -1)
                    {
                        return;
                    }
                    else if (index > bank.Transactions.Count)
                    {
                        Console.WriteLine("Error: Please enter a number between 1 and " + bank.Transactions.Count);
                    }
                    else
                    {
                        break;

                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Please enter a valid number.");
                }

            } while (true);

            // Perform the rollback operation
            try
            {
                bank.RollbackTransaction(bank.Transactions[index - 1]);
                Console.WriteLine("Rollback transaction successful.");
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }

        static void Main(string[] args)
        {
            Bank bank = new Bank();
            MenuOption option;

            while (true)
            {
                option = ReadUserOption();

                switch (option)
                {
                    case MenuOption.AddAccount:
                        Console.WriteLine("\nAdding an account...");
                        AddAccount(bank);
                        break;
                    case MenuOption.Withdraw:
                        Console.WriteLine("\nPerforming withdrawal operation...");
                        DoWithdraw(bank);
                        break;
                    case MenuOption.Deposit:
                        Console.WriteLine("\nPerforming deposit operation...");
                        DoDeposit(bank);
                        break;
                    case MenuOption.Transfer:
                        Console.WriteLine("Performing transfer operation...");
                        DoTransfer(bank);
                        break;
                    case MenuOption.Print:
                        Console.WriteLine("\nPrinting account's information...");
                        DoPrint(bank);
                        break;
                    case MenuOption.Rollback:
                        Console.WriteLine("\nPrinting transaction history...");
                        DoRollback(bank);
                        break;
                    case MenuOption.Quit:
                        Console.WriteLine("\nQuitting...");
                        return;
                }
            }

        }
    }
}
