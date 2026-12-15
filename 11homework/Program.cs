using System;

namespace Exercise13_1
{
    public class BankTransaction
    {
        private readonly decimal _amount;
        private readonly DateTime _date;

        public BankTransaction(decimal amount, DateTime date)
        {
            _amount = amount;
            _date = date;
        }
        
        public decimal Amount => _amount;
        public DateTime Date => _date;
    }

    
    public class BankAccount
    {
        private readonly string _accountNumber;
        private readonly string _accountType;
        private string _holderName;
        private readonly BankTransaction[] _transactions = new BankTransaction[10];
        private int _transactionCount = 0;

        public BankAccount(string accountNumber, string accountType, string holderName)
        {
            _accountNumber = accountNumber;
            _accountType = accountType;
            _holderName = holderName;
        }

        
        public string AccountNumber => _accountNumber;
        public string AccountType => _accountType;

        
        public string HolderName
        {
            get => _holderName;
            set => _holderName = value;
        }

        public void AddTransaction(BankTransaction transaction)
        {
            if (_transactionCount < _transactions.Length)
            {
                _transactions[_transactionCount++] = transaction;
            }
        }

        public void PrintTransactions()
        {
            Console.WriteLine($"Операции по счету {AccountNumber}:");
            for (int i = 0; i < _transactionCount; i++)
            {
                Console.WriteLine($"  Сумма: {_transactions[i].Amount}, Дата: {_transactions[i].Date}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("13.1");
            BankAccount account = new BankAccount("123456", "Депозитный", "Иван Иванов");
            account.AddTransaction(new BankTransaction(1000m, DateTime.Now));
            
            Console.WriteLine($"Счет: {account.AccountNumber}, Тип: {account.AccountType}, Владелец: {account.HolderName}");
            
            
            account.HolderName = "Петр Петров";
            Console.WriteLine($"Новый владелец: {account.HolderName}");
            
            account.PrintTransactions();
        }
    }
}