using System;
using System.Collections.Generic;

namespace StudentPaymentPortalDemo.Web.Models
{
    public class TuitionInvoice
    {
        public int Id { get; set; }
        public int ContractId { get; set; }
        public int SemesterId { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual Contract Contract { get; set; }
        public virtual Semester Semester { get; set; }
        public virtual ICollection<PaymentTransaction> Transactions { get; set; }
    }
}
