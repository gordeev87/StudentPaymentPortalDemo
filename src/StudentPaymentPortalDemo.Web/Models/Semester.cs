using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentPaymentPortalDemo.Web.Models
{
    public class Semester
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public virtual ICollection<TuitionInvoice> Invoices { get; set; }
    }
}
