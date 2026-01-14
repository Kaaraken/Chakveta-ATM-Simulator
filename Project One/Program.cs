using System;
//first project after a while, dont be harsh.

class Program()
{
    public static void Main()
    {
        int Pincode = 123;
        decimal Balance = 10000m;
        int Attempts = 3;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("--------------------------------");
        Console.WriteLine("Welcome to Chakveta's Banks ATM!");
        Console.WriteLine("--------------------------------");

        Console.Write("Enter your name: ");
        string UserName = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(UserName))
        {
            UserName = "User";
        }

        while (Attempts > 0)
        {



            Console.Write("Enter your Pincode: ");
            
            if (int.TryParse(Console.ReadLine(),out int enteredPin) && enteredPin == Pincode)
            {
                ShowMenu(Balance, UserName);
                return;
            }
            else
            {
                Attempts--;
                Console.WriteLine($"Incorrect Pincode. You have {Attempts} attempts left.");
            }
        }
        Console.WriteLine("Your Card has been blocked contact our Support or else gtfo :)");
    }

    public static void ShowMenu(decimal Balance,string UserName)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("---------------------------------");
            Console.WriteLine($"     {UserName}'s   SPACE     ");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("1.Check Balance");
            Console.WriteLine("2.Deposit");
            Console.WriteLine("3.Witdraw");
            Console.WriteLine("4.Exit");
            Console.WriteLine("---------------------------------");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Clear();
                    Console.WriteLine($"Your current balance is: {Balance}");
                    break;
                case "2":
                    Console.Clear();
                    Console.WriteLine("You cant currently access this cause we are just lazy :)");
                    break;
                case "3":
                    Console.Clear();
                    Console.Write("What amount are you withdrawing today: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                    {
                        if (withdrawAmount > Balance)
                        {
                            Console.WriteLine("Insufficient funds to withdraw.");
                        }
                        else
                        {
                            Balance -= withdrawAmount;
                            Console.WriteLine($"You have successfully withdrawn {withdrawAmount}GEL. Your new balance is {Balance}GEL.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid amount entered.");
                    }

                    break;

                case "4":
                    Console.Clear();
                    Console.WriteLine("Thank you for your visit!");
                    return;
                default:
                    Console.WriteLine("Invalid Case!");
                    break;

            }
            Console.WriteLine("Press any key to return...");
            Console.ReadKey();
        }

    }
}