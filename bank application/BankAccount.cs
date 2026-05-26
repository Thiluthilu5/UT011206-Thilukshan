using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bank_application
{
    internal class BankAccount
    {
        public string AccountHolder;
        public int AccountNumber;
        public decimal Balance;



        public BankAccount(string accountHolder, int accountNumber, decimal balance)
        {
            AccountHolder = accountHolder;
            AccountNumber = accountNumber;
            Balance = balance; ;
        }
        public void DisplayDetails()
        {
            BankAccount account = new BankAccount("Thilu", 12345678, 3000);

            Console.WriteLine($"AccountHolder : {AccountHolder}");
            Console.WriteLine($"AccountNumber : {AccountNumber}");
            Console.WriteLine($"Balance : {Balance}");

        }



        class Deposit
        {
            public decimal AccountBalance { get; private set; }

            public void deposit(decimal amount)
            {
                AccountBalance += amount;
                Console.WriteLine($"Deposited: {amount}");
            }
        }
        public bool Withdraw(decimal amount)
        {
            if (amount <= AccountBalance)
            {
                AccountBalance -= amount;
                return true;
            }
            return false;

        }

        //bool result = BankAccount.Withdraw(2000);


        private decimal AccountBalance;

    }
    //BankAccount.Deposit();
    //BankAccount.Withdraw();

}



