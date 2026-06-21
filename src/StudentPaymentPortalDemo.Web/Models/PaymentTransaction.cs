using System;
using System.ComponentModel.DataAnnotations;

namespace StudentPaymentPortalDemo.Web.Models
{
    public class PaymentTransaction
    {
        public int Id { get; set; }
        public int TuitionInvoiceId { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }

        [StringLength(100)]
        public string GatewayName { get; set; }

        [StringLength(100)]
        public string GatewayTransactionId { get; set; }

        [StringLength(30)]
        public string CardMask { get; set; }

        [StringLength(30)]
        public string AuthorizationCode { get; set; }

        [StringLength(300)]
        public string GatewayMessage { get; set; }

        public DateTime ProcessedAt { get; set; }

        public virtual TuitionInvoice TuitionInvoice { get; set; }
    }
}
