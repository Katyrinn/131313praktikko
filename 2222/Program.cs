using System;

namespace _1313
{
    class Program
    {
        class BankAccount
        {
            public string AccountNumber;
            public decimal Balance;
            public string Owner;

            public BankAccount(string accountNumber, string owner, decimal balance = 0)
            {
                AccountNumber = accountNumber;
                Owner = owner;
                Balance = balance;
            }

            public virtual void Deposit(decimal amount)
            {
                Balance += amount;
                Console.WriteLine($"Пополнение: +{amount}. Баланс: {Balance}");
            }

            public virtual void Withdraw(decimal amount)
            {
                Balance -= amount;
                Console.WriteLine($"Снятие: -{amount}. Баланс: {Balance}");
            }
        }

        class CheckingAccount : BankAccount
        {
            public decimal Over;

            public CheckingAccount(string accountNumber, string owner, decimal over)
                : base(accountNumber, owner)
            {
                Over = over;
            }
        }

        class SavingsAccount : BankAccount
        {
            public decimal InterestRate;

            public SavingsAccount(string accountNumber, string owner, decimal interestRate)
                : base(accountNumber, owner)
            {
                InterestRate = interestRate;
            }
        }

        class CreditAccount : BankAccount
        {
            public decimal CreditLimit;
            public DateTime Dater;

            public CreditAccount(string accountNumber, string owner, decimal creditLimit, DateTime Date)
                : base(accountNumber, owner, creditLimit)
            {
                CreditLimit = creditLimit;
                Dater = Date;
            }
        }

        static void Main(string[] args)
        {
            BankAccount[] accounts = {
                new SavingsAccount("6456333899", "Иван", 6.0m),
                new CheckingAccount("9877564", "Мария", 1000),
                new CreditAccount("64556897989", "Алексей", 50000, new DateTime(2025, 12, 31))
            };

            foreach (BankAccount account in accounts)
            {
                account.Deposit(1000);
                account.Withdraw(500);
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}