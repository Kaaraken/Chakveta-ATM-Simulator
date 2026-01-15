//first project after a while, dont be harsh.

class Program()
{
    public static void Main()
    {
        int Pincode = 123;
        decimal Balance = 10000m;
        int Attempts = 3;
        decimal LoanMax = 50000m;
        decimal LoanMin = 1000m;
        Console.WriteLine("====================================");
        Console.WriteLine("||Welcome to Chakveta's Banks ATM!||");
        Console.WriteLine("====================================");

        Console.Write("Enter your name: ");
        string UserName = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(UserName))
        {
            UserName = "User";
        }

        while (Attempts > 0)
        {



            Console.Write("Enter your Pincode: ");

            if (int.TryParse(Console.ReadLine(), out int enteredPin) && enteredPin == Pincode)
            {
                ShowMenu(Balance, UserName,LoanMax,LoanMin);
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

    public static void ShowMenu(decimal Balance, string UserName,decimal LoanMax, decimal LoanMin)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("---------------------------------");
            Console.WriteLine($"||       {UserName}s   SPACE         ||");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("1.Check Balance");
            Console.WriteLine("2.Deposit");
            Console.WriteLine("3.Witdraw");
            Console.WriteLine("4.Take Loan");
            Console.WriteLine("5.Exit");
            Console.WriteLine("---------------------------------");
            Console.Write("Type down number: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Clear();
                    Console.WriteLine($"Your current balance is: {Balance}");
                    break;

                case "2":
                    Console.Clear();
                    Console.Write($"{UserName} How much are you depositing today: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                    {
                        if (depositAmount < 0)
                        {
                            Console.WriteLine("You can't do that, Try again.");
                        }
                        else
                        {
                            Balance += depositAmount;
                            Console.WriteLine($"You have successfully deposited {depositAmount}GEL into your account. Your new balance is {Balance}GEL.");
                        }
                    }
                    break;

                case "3":
                    Console.Clear();
                    Console.Write("How Much are you withdrawing today: ");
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
                    Console.WriteLine("Are you sure you want to take loan?");
                    Console.WriteLine("Please answer with either 1 (yes) or 2 (no).");
                    string answerLoan = Console.ReadLine()?.Trim();

                    if (answerLoan == "1")
                    {
                        Console.Clear();
                        Console.WriteLine("Wonderful! You can take loan from 1000GEL-50000GEL.");
                        Console.WriteLine("--------------------------------------------------");
                        Console.Write("Write how big of a loan you are going to take: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal loanAmount))
                        {
                            if (loanAmount > LoanMax)
                            {
                                Console.Clear();
                                Console.WriteLine("You cant take that big of a Loan! Try lower amount.");
                            }
                            else if (loanAmount < LoanMin)
                            {
                                Console.Clear();
                                Console.WriteLine("You cant take that small of a Loan! Try higher amount.");
                            }
                            else
                            {
                                Console.Clear();
                                Balance += loanAmount;
                                Console.WriteLine($"You have successfully taken a loan of {loanAmount}GEL. Your new balance is {Balance}GEL.");
                            }
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("Invalid loan amount entered.");
                        }
                    }
                    else if (answerLoan == "2")
                    {
                        Console.Clear();
                        Console.WriteLine("Loan Cancelled.");
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Invalid selection. Loan cancelled.");
                    }

                    break;


                case "5":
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
