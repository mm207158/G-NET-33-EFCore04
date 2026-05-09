using G_NET_33_EFCore04.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_33_EFCore04.Models
{
    public class CustomerAccount
    {
        [Key]
        public int OwnershipId { get; set; }

      
        public int AccountId { get; set; }
        public int CustomerId { get; set; }

        public DateOnly OwnershipStartDate { get; set; }
        public OwnerShipType OwnershipType { get; set; }
        public OwnerShipStatus Status { get; set; } = OwnerShipStatus.Active;

        public Account Account { get; set; } 
        public Customer Customer { get; set; } 
    }
}
