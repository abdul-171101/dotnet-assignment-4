using System;

namespace SimpleBankingApp
{
    // The BankAccount class handles the core logic
    class BankAccount
    {
        public string Owner { get; private set; }
        public decimal Balance { get; private set; }

        public BankAccount(string owner, decimal initialBalance)
        {
            if (string.IsNullOrWhiteSpace(owner))
                throw new ArgumentException("Owner name cannot be empty.");

            if (initialBalance < 0)
                throw new ArgumentException("Initial balance cannot be negative.");

            Owner = owner;
            Balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive.");

            Balance += amount;
            Console.WriteLine($"Successfully deposited {amount:C}. New balance: {Balance:C}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be positive.");

            if (amount > Balance)
                throw new InvalidOperationException("Insufficient funds for this withdrawal.");

            Balance -= amount;
            Console.WriteLine($"Successfully withdrew {amount:C}. New balance: {Balance:C}");
        }

        public void DisplayBalance()
        {
            Console.WriteLine($"Account Holder: {Owner} | Current Balance: {Balance:C}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Simple Banking System ---");

            Console.Write("Enter account holder name: ");
            string name = Console.ReadLine();

            BankAccount myAccount;

            try
            {
                myAccount = new BankAccount(name, 0m);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return;
            }

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n1. Deposit | 2. Withdraw | 3. Balance Inquiry | 4. Exit");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Enter deposit amount: ");
                            if (!decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                                throw new FormatException("Invalid deposit amount.");

                            myAccount.Deposit(depositAmount);
                            break;

                        case "2":
                            Console.Write("Enter withdrawal amount: ");
                            if (!decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                                throw new FormatException("Invalid withdrawal amount.");

                            myAccount.Withdraw(withdrawAmount);
                            break;

                        case "3":
                            myAccount.DisplayBalance();
                            break;

                        case "4":
                            running = false;
                            Console.WriteLine("Exiting... Goodbye!");
                            break;

                        default:
                            Console.WriteLine("Invalid selection. Please try again.");
                            break;
                    }
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"Input Error: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Validation Error: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Transaction Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected Error: {ex.Message}");
                }
            }
        }
    }
}