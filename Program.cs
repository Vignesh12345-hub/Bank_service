// See https://aka.ms/new-console-template for more information
using bankservicesystem;
using System;

 public class Program
{
    public static void Main(String[]args)
    {
        BankService bank = new BankService();
        bank.LoadFromFile();

        while (true)
        {
            Console.WriteLine("\n------ BANK Service ------");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. Deposit Money");
            Console.WriteLine("3. Withdraw Money");
            Console.WriteLine("4. Transfer Money");
            Console.WriteLine("5. View Account Details");
            Console.WriteLine("6. View Transaction History");
            Console.WriteLine("0. Exit");

            int choice = Convert.ToInt32(Console.ReadLine());

            try
            {
                if (choice == 1)
                {
                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Type (Savings/Current): ");
                    string type = Console.ReadLine();

                    Console.Write("Initial Balance: ");
                    decimal bal = Convert.ToDecimal(Console.ReadLine());

                    bank.CreateAccount(name, type, bal);
                }

                else if (choice == 2)
                {
                    Console.Write("Account No: ");
                    int no = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Amount: ");
                    decimal amt = Convert.ToDecimal(Console.ReadLine());

                    bank.GetAccount(no).Deposit(amt);
                }

                else if (choice == 3)
                {
                    Console.Write("Account No: ");
                    int no = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Amount: ");
                    decimal amt = Convert.ToDecimal(Console.ReadLine());

                    bank.GetAccount(no).Withdraw(amt);
                }

                else if (choice == 4)
                {
                    Console.Write("From Account: ");
                    int from = Convert.ToInt32(Console.ReadLine());

                    Console.Write("To Account: ");
                    int to = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Amount: ");
                    decimal amt = Convert.ToDecimal(Console.ReadLine());

                    bank.Transfer(from, to, amt);
                }

                else if (choice == 5)
                {
                    Console.Write("Account No: ");
                    int no = Convert.ToInt32(Console.ReadLine());

                    bank.GetAccount(no).DisplayAccountInfo();
                }

                else if (choice == 6)
                {
                    Console.Write("Account No: ");
                    int no = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Last N transactions: ");
                    int n = Convert.ToInt32(Console.ReadLine());

                    bank.ShowTransactions(no, n);
                }

                else if (choice == 0)
                {
                    break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error : " + ex.Message);
            }
        }
    }
}
