using c_entity04.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace c_entity04.Models
{
    public class BankTransaction
    {
        public int TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        public decimal Amount { get; set; }

        public TransactionType TransactionType { get; set; }

        public string Note { get; set; }

        public string AccountNumber { get; set; }

        public Account Account { get; set; }
    }
}