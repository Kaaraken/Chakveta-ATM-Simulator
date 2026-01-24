using Project_One.Models;
namespace Project_One.Services
{
    public class ATM
    {
        private readonly User user = new User();
        private readonly decimal LoanMin = 1000m;
        private readonly decimal LoanMax = 50000m;
        private int attemptsLeft = 3;

        public ATM()
        {
            LoadBalanceAndPin();
        }

        public void Start()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("||Welcome to Chakveta's Banks ATM!||");
            Console.WriteLine("====================================");

            if (!Login())
            {
                Console.WriteLine("Your Card has been blocked. Contact support.");
                return;
            }

            ShowMenu();
        }

        private bool Login()
        {
            while (attemptsLeft > 0)
            {
                Console.Write("Enter your Pincode: ");
                if (int.TryParse(Console.ReadLine(), out int enteredPin) && user.CheckPin(enteredPin))
                {
                    Console.WriteLine($"\nWelcome back, {user.Name}!");
                    return true;
                }

                attemptsLeft--;
                Console.WriteLine($"Wrong PIN. {attemptsLeft} attempts left.");
            }
            return false;
        }

        private void ShowMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"|| YOUR SPACE ||  ");
                Console.WriteLine("---------------------------------");
                Console.WriteLine("1. Check Balance");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Take Loan");
                Console.WriteLine("5. Change Pin");
                Console.WriteLine("6. Exit");
                Console.WriteLine("---------------------------------");
                Console.Write("→ ");

                string? choice = Console.ReadLine()?.Trim();

                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine($"Current balance: {user.Balance} GEL");
                        break;

                    case "2":
                        HandleDeposit();
                        break;

                    case "3":
                        HandleWithdraw();
                        break;

                    case "4":
                        HandleLoan();
                        break;
                    case "5":
                        Console.Write("Enter current PIN: ");
                        if (!int.TryParse(Console.ReadLine(), out int oldPin))
                        {
                            Console.WriteLine("Invalid input.");
                            break;
                        }
                        Console.Write("Enter new PIN (4 digits recommended): ");
                        if (!int.TryParse(Console.ReadLine(), out int newPin) || newPin < 1000 || newPin > 9999)
                        {
                            Console.WriteLine("New PIN must be a 4-digit number.");
                            break;
                        }
                        if (user.ChangePin(oldPin, newPin))
                        {
                            SaveBalanceAndPin();
                            Console.WriteLine("PIN changed successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to change PIN. Incorrect current PIN.");
                        }
                        break;

                    case "6":
                        SaveBalanceAndPin();
                        Console.WriteLine("Thank you for using Chakveta's ATM. Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Try 1–5.");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        private void SaveBalanceAndPin()
        {
            try
            {
                File.WriteAllText("save.txt", $"{user.Pin}\n{user.Balance}");
            }
            catch { }
        }

        private void LoadBalanceAndPin()
        {
            if (File.Exists("save.txt"))
            {
                try
                {
                    var lines = File.ReadAllLines("save.txt");
                    if (lines.Length == 2 &&
                        int.TryParse(lines[0], out int p) &&
                        decimal.TryParse(lines[1], out decimal b))
                    {
                        user.Pin = p;
                        user.Balance = b;
                    }
                }
                catch { }
            }

        }
        private void HandleDeposit()
        {
            Console.Write("Amount to deposit: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                user.Balance += amount;
                SaveBalanceAndPin();
                Console.WriteLine($"Success! Deposited {amount} GEL. New balance: {user.Balance} GEL");
            }
            else
            {
                Console.WriteLine("Invalid amount.");
            }
        }

        private void HandleWithdraw()
        {
            Console.Write("Amount to withdraw: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                if (amount <= user.Balance)
                {
                    user.Balance -= amount;
                    SaveBalanceAndPin();
                    Console.WriteLine($"Success! Withdrew {amount} GEL. New balance: {user.Balance} GEL");
                }
                else
                {
                    Console.WriteLine("Not enough money.");
                }
            }
            else
            {
                Console.WriteLine("Invalid amount.");
            }
        }

        private void HandleLoan()
        {
            Console.WriteLine("Take a loan? 1 = Yes, 2 = No");
            string? answer = Console.ReadLine()?.Trim();

            if (answer != "1")
            {
                Console.WriteLine("Loan cancelled.");
                return;
            }

            Console.WriteLine($"Loans available: {LoanMin} – {LoanMax} GEL");
            Console.Write("Loan amount: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                if (amount >= LoanMin && amount <= LoanMax)
                {
                    user.Balance += amount;
                    SaveBalanceAndPin();
                    Console.WriteLine($"Success! Loan {amount} GEL added. New balance: {user.Balance} GEL");
                }
                else
                {
                    Console.WriteLine($"Amount must be between {LoanMin} and {LoanMax} GEL.");
                }
            }
            else
            {
                Console.WriteLine("Invalid amount.");
            }
        }
    }
}
