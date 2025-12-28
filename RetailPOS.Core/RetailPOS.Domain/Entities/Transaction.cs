using System;

namespace RetailPOS.Domain.Entities
{
    public class Transaction
    {
        public int TransactionId { get; set; }

        public decimal TotalAmount { get; set; }

        public string PaymentType { get; set; } = string.Empty;

        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
