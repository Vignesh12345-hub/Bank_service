using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bankservicesystem
{
    public abstract class BankAccount
    {
        public int accountNumber { get; set; }
        public string accountHolderName { get; set; }
        public string accountType { get; set; }
        public decimal balance { get; set; }
        public BankAccount()
        {
            accountNumber = accountNumber;
            accountHolderName = accountHolderName;
            accountType = accountType;
            balance = balance;
        }
        public virtual void Deposit(decimal amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Deposit amount cannot be negative.");
                balance += amount;
                Console.WriteLine($"Deposited {amount:C} to account {accountNumber}. New balance: {balance:C}");
            }
        }
        public void Withdraw(decimal amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Withdrawal amount cannot be negative.");
                balance -= amount;
                Console.WriteLine($"Withdrew {amount:C} from account {accountNumber}. New balance: {balance:C}");
            }
        }
        public void DisplayAccountInfo()
        {
            Console.WriteLine($"Account Number: {accountNumber}");
            Console.WriteLine($"Account Holder Name: {accountHolderName}");
            Console.WriteLine($"Account Type: {accountType}");
            Console.WriteLine($"Balance: {balance:C}");
        }
    }

    }
