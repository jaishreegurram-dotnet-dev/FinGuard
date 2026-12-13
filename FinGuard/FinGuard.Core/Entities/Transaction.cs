using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace FinGuard.Core.Entities
{

    public class Transaction
    {
        public Guid TransactionId { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "EUR";
        public string TransactionType { get; set; } = string.Empty;
        public string  Country { get; set;  } = string.Empty;
        public string Status {  get; set; } = "Pending";
        public DateTime TransactionDate { get; set; }


        private Transaction()
        {
        }

        public Transaction(string accNumber, decimal amount, string currency, string transType, string country)
        {
            if (String.IsNullOrEmpty(accNumber))
                throw new ArgumentNullException("Account Number is required");

            if (amount <= 0)
                throw new ArgumentException("Amount is required");

            if (String.IsNullOrEmpty(currency))
                throw new ArgumentNullException("Currency is required");

            if (String.IsNullOrEmpty(transType))
                throw new ArgumentNullException("Transaction Type is required");

            if (String.IsNullOrEmpty(country))
                throw new ArgumentNullException("Country is required");

            TransactionId = Guid.NewGuid();
            AccountNumber = accNumber;
            Amount = amount;
            Currency = currency;
            TransactionType = transType;
            Country = country;
            TransactionDate = DateTime.UtcNow;
        }
    }
}
