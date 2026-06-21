using System.Data.Entity;
using StudentPaymentPortalDemo.Web.Models;

namespace StudentPaymentPortalDemo.Web.Data
{
    public class PaymentPortalContext : DbContext
    {
        public PaymentPortalContext() : base("PaymentPortalContext")
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Semester> Semesters { get; set; }
        public DbSet<TuitionInvoice> TuitionInvoices { get; set; }
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
    }
}
