using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentPaymentPortalDemo.Web.Models
{
    public class Contract
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string ContractNumber { get; set; }

        public int StudentId { get; set; }
        public virtual Student Student { get; set; }

        public virtual ICollection<TuitionInvoice> Invoices { get; set; }
    }
}
