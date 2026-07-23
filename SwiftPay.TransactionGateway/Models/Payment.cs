using Microsoft.AspNetCore.Mvc;
using SwiftPay.TransactionGateway.Enums;

namespace SwiftPay.TransactionGateway.Models
{
    public class Payment
    {

        public Guid PaymentId { get; set; }
        

        public int SenderId { get; set; }

        public int ReceiverId { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; }

        public PaymentStatus status { get; set; }

        public DateTime CreatedAt { get; set; }

    }
}
