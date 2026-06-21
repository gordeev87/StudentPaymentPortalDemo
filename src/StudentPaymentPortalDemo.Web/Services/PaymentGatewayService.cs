using System;
using StudentPaymentPortalDemo.Web.Models;

namespace StudentPaymentPortalDemo.Web.Services
{
    public class PaymentGatewayService
    {
        public PaymentGatewayResult ProcessPayment(string cardNumber, string expiry, string cvv, decimal amount)
        {
            var normalizedCard = (cardNumber ?? string.Empty).Replace(" ", string.Empty).Replace("-", string.Empty);

            if (normalizedCard.EndsWith("0000"))
            {
                return new PaymentGatewayResult
                {
                    Status = PaymentStatus.Declined,
                    TransactionId = "MTS-Bank-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper(),
                    AuthorizationCode = string.Empty,
                    Message = "Payment declined by gateway"
                };
            }

            return new PaymentGatewayResult
            {
                Status = PaymentStatus.Paid,
                TransactionId = "MTS-Bank-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper(),
                AuthorizationCode = new Random().Next(100000, 999999).ToString(),
                Message = "Payment successfully processed"
            };
        }

        public string MaskCard(string cardNumber)
        {
            var value = (cardNumber ?? string.Empty).Replace(" ", string.Empty).Replace("-", string.Empty);
            if (value.Length < 4)
            {
                return "****";
            }

            return "**** **** **** " + value.Substring(value.Length - 4);
        }
    }
}
