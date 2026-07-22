using SwiftPay.TransactionGateway.Enums;

namespace SwiftPay.TransactionGateway.DTO
{
    public class PaymentResponseDTO
    {

        public Guid PaymentId { get; set; }

        public decimal Amount { get; set; }

        public string Currency {  get; set; }

        public PaymentStatus Status { get; set; }

        public string CreatedAt { get; set; }



    }
}
