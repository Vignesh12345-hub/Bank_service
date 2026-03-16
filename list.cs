using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bankservicesystem
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.IO;

    public class BankService
    {
        List<BankAccount> accounts = new List<BankAccount>();
        Dictionary<int, BankAccount> account = new Dictionary<int, BankAccount>();

        string file = "node.txt";

        public void CreateAccount(string name, string type, decimal balance)
        {
            BankAccount acc;

            if (type.ToLower() == "savings")
                acc = new SavingsAccount(name, balance);
            else
                acc = new CurrentAccount(name, balance);

            accounts.Add(acc);
            account[acc.accountNumber] = acc;

            SaveToFile();

            Console.WriteLine("Account Created Successfully");
            Console.WriteLine("Account Number : " + acc.accountNumber);
        }

        public BankAccount GetAccount(int accNo)
        {
            if (!account.ContainsKey(accNo))
                throw new AccountNotFoundException("Account not found");

            return account[accNo];
        }

        public void Transfer(int from, int to, decimal amount)
        {
            var acc1 = GetAccount(from);
            var acc2 = GetAccount(to);

            acc1.Withdraw(amount);
            acc2.Deposit(amount);

            Console.WriteLine("Transfer Successful");
        }

        public void ShowTransactions(int accNo, int n)
        {
            var acc = GetAccount(accNo);

            var last = acc.Transactions
                         .OrderByDescending(x => x)
                         .Take(n);

            foreach (var t in last)
                Console.WriteLine(t);
        }

        public void SaveToFile()
        {
            var data = accounts
                .Select(a => $"{a.accountNumber},{a.accountHolderName},{a.accountType},{a.balance}");

            File.WriteAllText(file, string.Join("\n", data));
        }

        public void LoadFromFile()
        {
            if (!File.Exists(file))
                return;

            var lines = File.ReadAllLines(file);

            foreach (var line in lines)
            {
                var parts = line.Split(',');

                string name = parts[1];
                string type = parts[2];
                decimal bal = decimal.Parse(parts[3]);

                CreateAccount(name, type, bal);
            }
        }
    }
    
    
}
