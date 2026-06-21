using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentPaymentPortalDemo.Web.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string FullName { get; set; }

        [Required]
        [StringLength(50)]
        public string GroupName { get; set; }

        public virtual ICollection<Contract> Contracts { get; set; }
    }
}
