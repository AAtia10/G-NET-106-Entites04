using c_entity04.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace c_entity04.Models
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }

        public string AccountNumber { get; set; }

        public OwnershipType OwnershipType { get; set; }

        public DateTime OwnershipStartDate { get; set; }

        public Customer Customer { get; set; }

        public Account Account { get; set; }
    }
}