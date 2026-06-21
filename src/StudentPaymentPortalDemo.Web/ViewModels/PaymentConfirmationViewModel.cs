namespace StudentPaymentPortalDemo.Web.ViewModels
{
    public class PaymentConfirmationViewModel
    {
        public int InvoiceId { get; set; }
        public string StudentFullName { get; set; }
        public string GroupName { get; set; }
        public string ContractNumber { get; set; }
        public string SemesterName { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
    }
}
