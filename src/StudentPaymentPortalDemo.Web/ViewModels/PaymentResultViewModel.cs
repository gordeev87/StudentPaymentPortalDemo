namespace StudentPaymentPortalDemo.Web.ViewModels
{
    public class PaymentResultViewModel
    {
        public string StudentFullName { get; set; }
        public string ContractNumber { get; set; }
        public string SemesterName { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string GatewayName { get; set; }
        public string GatewayTransactionId { get; set; }
        public string AuthorizationCode { get; set; }
        public string CardMask { get; set; }
        public string GatewayMessage { get; set; }
    }
}
