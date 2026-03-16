using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bankservicesystem
{
    public class SavingsAccount : BankAccount
    {
        public SavingsAccount(string name, decimal balance) : base( name, balance)
        {
            accountType = "Savings";
        }
    }
    public class CurrentAccount : BankAccount
    {
        public CurrentAccount(string name, decimal balance) : base(name, balance)
        {
            accountType = "Current";
        }
    }
    
    
}
