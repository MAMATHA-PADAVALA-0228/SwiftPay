
using SwiftPay.TransactionGateway.Models;
using SwiftPay.TransactionGateway.Enums;



namespace SwiftPay.TransactionGateway.Repositories.Interfaces

{
    public interface IPaymentRepository
    {

        Payment CreatePayment(Payment payment);

        Payment? GetPaymentById(Guid paymentId);

        bool UpdatePaymentStatus(Guid paymentId, PaymentStatus status);

    }
}
