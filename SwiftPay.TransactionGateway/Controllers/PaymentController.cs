
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SwiftPay.TransactionGateway.DTO;
using SwiftPay.TransactionGateway.Enums;

namespace SwiftPay.TransactionGateway.Controllers
{

    [ApiController]
    [Route("v1/payments")]
    public class PaymentController : ControllerBase
    {

        [HttpPost]
        public IActionResult CreatePayment(PaymentRequestDTO paymentRequestDTO)
        {

            var response = new PaymentResponseDTO
            {
                PaymentId = Guid.NewGuid(),
                Amount = paymentRequestDTO.Amount,
                Currency = paymentRequestDTO.Currency,
                Status = PaymentStatus.Pending,
                CreatedAt = DateTime.UtcNow.ToString("o") // ISO 8601
            };

                return
                Ok(response);
        }
}
        


 }

