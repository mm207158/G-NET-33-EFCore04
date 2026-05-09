using G_NET_33_EFCore04.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_33_EFCore04.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public AccountType AccountType{ get; set; }
        public DateOnly OpeningDate { get; set; }
        public decimal CurrentBalance { get; set; }
        public int BranchId { get; set; }
        public int MyProperty { get; set; }
        public Branch Branch { get; set; }
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new HashSet<CustomerAccount>();
        public ICollection<Transaction> Transactions{ get; set; } = new HashSet<Transaction>();
    }
}
