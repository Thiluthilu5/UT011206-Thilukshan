using System;

namespace bank_application
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string accountHolder = "Thilu";
            int accountNumber = 12345678;
            decimal balance = 3000.45m;

            ShowWelcome();

            while (true)
            {
                ShowMenu();

                Console.Write("Choose an option: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                Console.Clear();

                switch (choice)
                {
                    case 1:
                        ShowAccountDetails(accountHolder, accountNumber, balance);
                        break;

                    case 2:
                        balance = CheckBalance(balance);
                        break;

                    case 3:
                        balance = Deposit(balance);
                        break;

                    case 4:
                        balance = Withdraw(balance);
                        break;

                    case 5:
                        Console.WriteLine("Thank You For Using HNB Bank");
                        return;

                    default:
                        Console.WriteLine("Invalid Choice!");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        
        static void ShowWelcome()
        {
            Console.WriteLine("================================");
            Console.WriteLine("        HNB BANK");
            Console.WriteLine("================================");
            Console.WriteLine("Welcome To HNB Banking App");
            Console.WriteLine("================================\n");
        }

        static void ShowMenu()
        {
            Console.WriteLine("========== MENU ==========");
            Console.WriteLine("1. Show Account Details");
            Console.WriteLine("2. Check Balance");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. Exit");
            Console.WriteLine("==========================");
        }

       
        static void ShowAccountDetails(string name, int accountNumber, decimal balance)
        {
            Console.WriteLine("------ ACCOUNT DETAILS ------");
            Console.WriteLine("Account Holder : " + name);
            Console.WriteLine("Account Number : " + accountNumber);
            Console.WriteLine("Current Balance: Rs. " + balance.ToString("F2"));
        }

        
        static decimal CheckBalance(decimal balance)
        {
            Console.WriteLine("Current Balance: Rs. " + balance.ToString("F2"));
            return balance;
        }

        
        static decimal Deposit(decimal balance)
        {
            Console.Write("Enter Deposit Amount: ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            if (amount > 0)
            {
                balance += amount;

                Console.WriteLine("Deposit Successful!");
                Console.WriteLine("Updated Balance: Rs. " + balance.ToString("F2"));
            }
            else
            {
                Console.WriteLine("Invalid Deposit Amount!");
            }

            return balance;
        }

        
        static decimal Withdraw(decimal balance)
        {
            Console.Write("Enter Withdrawal Amount: ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            if (amount > 0)
            {
                if (amount <= balance)
                {
                    balance -= amount;

                    Console.WriteLine("Withdrawal Successful!");
                    Console.WriteLine("Remaining Balance: Rs. " + balance.ToString("F2"));
                }
                else
                {
                    Console.WriteLine("Insufficient Balance!");
                }
            }
            else
            {
                Console.WriteLine("Invalid Withdrawal Amount!");
            }

            return balance;





        }
    }
}