using Microsoft.AspNetCore.Mvc.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace SwiftPay.TransactionGateway.DTO
{
    public class PaymentRequestDTO
    {
        
        
        [Range(1,int.MaxValue)]
        public int SenderId { get; set; }


        
        [Range(1, int.MaxValue)]
        public int RecieverId { get; set; }


        [Range(0.01,double.MaxValue,ErrorMessage ="Amount Should Not Be Zero")]
        public decimal Amount { get; set; }

        [Required]
        public string Currency { get; set; } = string.Empty;

    }
}
