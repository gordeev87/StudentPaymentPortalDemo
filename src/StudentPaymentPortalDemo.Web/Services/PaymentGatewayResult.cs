using StudentPaymentPortalDemo.Web.Models;

namespace StudentPaymentPortalDemo.Web.Services
{
    public class PaymentGatewayResult
    {
        public PaymentStatus Status { get; set; }
        public string TransactionId { get; set; }
        public string AuthorizationCode { get; set; }
        public string Message { get; set; }
    }
}
