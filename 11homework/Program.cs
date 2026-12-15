using System;

namespace Exercise13_2
{
    public class BankTransaction
    {
        public decimal Amount { get; }
        public DateTime Date { get; }

        public BankTransaction(decimal amount, DateTime date)
        {
            Amount = amount;
            Date = date;
        }
    }

    public class BankAccount
    {
        private readonly BankTransaction[] _transactions = new BankTransaction[10];
        private int _count = 0;

        public void AddTransaction(BankTransaction transaction)
        {
            if (_count < _transactions.Length)
                _transactions[_count++] = transaction;
        }

        public BankTransaction this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException();
                return _transactions[index];
            }
            set
            {
                if (index < 0 || index >= _transactions.Length)
                    throw new IndexOutOfRangeException();
                _transactions[index] = value;
                if (index >= _count) _count = index + 1;
            }
        }

        public int TransactionCount => _count;
    }

    class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount();
            account.AddTransaction(new BankTransaction(500m, DateTime.Now.AddDays(-2)));
            account.AddTransaction(new BankTransaction(-200m, DateTime.Now.AddDays(-1)));
            Console.WriteLine($"Транзакция 0: {account[0].Amount} ({account[0].Date})");
            Console.WriteLine($"Транзакция 1: {account[1].Amount} ({account[1].Date})");
            account[1] = new BankTransaction(-250m, DateTime.Now);
            Console.WriteLine($"Транзакция 1: {account[1].Amount}");
        }
    }
}