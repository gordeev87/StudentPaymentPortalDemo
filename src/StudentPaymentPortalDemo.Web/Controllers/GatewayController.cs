using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using StudentPaymentPortalDemo.Web.Data;
using StudentPaymentPortalDemo.Web.Models;
using StudentPaymentPortalDemo.Web.Services;
using StudentPaymentPortalDemo.Web.ViewModels;

namespace StudentPaymentPortalDemo.Web.Controllers
{
    public class GatewayController : Controller
    {
        private readonly PaymentPortalContext _db = new PaymentPortalContext();
        private readonly PaymentGatewayService _gateway = new PaymentGatewayService();

        [HttpGet]
        public ActionResult Index(int invoiceId)
        {
            var invoice = LoadInvoice(invoiceId);
            if (invoice == null)
            {
                return HttpNotFound();
            }

            var model = new GatewayViewModel
            {
                InvoiceId = invoice.Id,
                StudentFullName = invoice.Contract.Student.FullName,
                ContractNumber = invoice.Contract.ContractNumber,
                SemesterName = invoice.Semester.Name,
                Amount = invoice.Amount
            };

            return View(model);
        }

        [HttpPost]
        public ActionResult Process(int invoiceId, string cardNumber, string expiry, string cvv, string cardholder)
        {
            var invoice = LoadInvoice(invoiceId);
            if (invoice == null)
            {
                return HttpNotFound();
            }

            if (string.IsNullOrWhiteSpace(cardNumber) || string.IsNullOrWhiteSpace(expiry) || string.IsNullOrWhiteSpace(cvv))
            {
                var model = new GatewayViewModel
                {
                    InvoiceId = invoice.Id,
                    StudentFullName = invoice.Contract.Student.FullName,
                    ContractNumber = invoice.Contract.ContractNumber,
                    SemesterName = invoice.Semester.Name,
                    Amount = invoice.Amount,
                    ErrorMessage = "Введите номер карты, срок действия и CVV."
                };

                return View("Index", model);
            }

            var result = _gateway.ProcessPayment(cardNumber, expiry, cvv, invoice.Amount);
            invoice.Status = result.Status;

            var transaction = new PaymentTransaction
            {
                TuitionInvoiceId = invoice.Id,
                Amount = invoice.Amount,
                Status = result.Status,
                GatewayName = "MTS BANK Payment Gateway",
                GatewayTransactionId = result.TransactionId,
                CardMask = _gateway.MaskCard(cardNumber),
                AuthorizationCode = result.AuthorizationCode,
                GatewayMessage = result.Message,
                ProcessedAt = DateTime.Now
            };

            _db.PaymentTransactions.Add(transaction);
            _db.SaveChanges();

            return RedirectToAction("Result", new { id = transaction.Id });
        }

        [HttpGet]
        public ActionResult Result(int id)
        {
            var transaction = _db.PaymentTransactions
                .Include(x => x.TuitionInvoice.Semester)
                .Include(x => x.TuitionInvoice.Contract.Student)
                .FirstOrDefault(x => x.Id == id);

            if (transaction == null)
            {
                return HttpNotFound();
            }

            var model = new PaymentResultViewModel
            {
                StudentFullName = transaction.TuitionInvoice.Contract.Student.FullName,
                ContractNumber = transaction.TuitionInvoice.Contract.ContractNumber,
                SemesterName = transaction.TuitionInvoice.Semester.Name,
                Amount = transaction.Amount,
                Status = transaction.Status.ToString(),
                GatewayName = transaction.GatewayName,
                GatewayTransactionId = transaction.GatewayTransactionId,
                AuthorizationCode = transaction.AuthorizationCode,
                CardMask = transaction.CardMask,
                GatewayMessage = transaction.GatewayMessage
            };

            return View(model);
        }

        private TuitionInvoice LoadInvoice(int invoiceId)
        {
            return _db.TuitionInvoices
                .Include(x => x.Semester)
                .Include(x => x.Contract.Student)
                .FirstOrDefault(x => x.Id == invoiceId);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
