#define DEBUG_ACCOUNT

using System;
using System.Diagnostics;

namespace Exercise14_1
{
    public class BankAccount
    {
        public string AccountNumber { get; }
        public string AccountType { get; }
        public string HolderName { get; set; }
        public decimal Balance { get; private set; }

        public BankAccount(string accountNumber, string accountType, string holderName, decimal initialBalance = 0)
        {
            AccountNumber = accountNumber;
            AccountType = accountType;
            HolderName = holderName;
            Balance = initialBalance;
        }

        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine($"Номер: {AccountNumber}");
            Console.WriteLine($"Тип: {AccountType}");
            Console.WriteLine($"Держатель: {HolderName}");
            Console.WriteLine($"Баланс: {Balance}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount("40817810099910004312", "Текущий", "Алексей Смирнов", 25000.50m);
            account.DumpToScreen();
        }
    }
}