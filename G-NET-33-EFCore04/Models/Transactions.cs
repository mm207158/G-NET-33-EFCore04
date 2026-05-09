using G_NET_33_EFCore04.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_33_EFCore04.Models
{
   public class Transaction
    {
        public int TransactionId { get; set; }
        public string TransactionNumber { get; set; } = null!;
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; }
        public string? Description { get; set; }

       
        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;
    }
}
