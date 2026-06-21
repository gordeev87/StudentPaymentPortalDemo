using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using StudentPaymentPortalDemo.Web.Data;
using StudentPaymentPortalDemo.Web.Models;
using StudentPaymentPortalDemo.Web.ViewModels;

namespace StudentPaymentPortalDemo.Web.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly PaymentPortalContext _db = new PaymentPortalContext();

        [HttpGet]
        public ActionResult Index()
        {
            var model = new PaymentIndexViewModel
            {
                Semesters = _db.Semesters
                    .OrderBy(x => x.Id)
                    .ToList()
                    .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name })
            };

            return View(model);
        }

        [HttpPost]
        public ActionResult Index(int? selectedSemesterId)
        {
            if (!selectedSemesterId.HasValue)
            {
                var model = new PaymentIndexViewModel
                {
                    Message = "Выберите семестр.",
                    Semesters = _db.Semesters
                        .OrderBy(x => x.Id)
                        .ToList()
                        .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name })
                };

                return View(model);
            }

            var invoice = _db.TuitionInvoices
                .Include(x => x.Semester)
                .Include(x => x.Contract.Student)
                .FirstOrDefault(x => x.SemesterId == selectedSemesterId.Value);

            if (invoice == null)
            {
                var model = new PaymentIndexViewModel
                {
                    Message = "Начисление за выбранный семестр не найдено.",
                    Semesters = _db.Semesters
                        .OrderBy(x => x.Id)
                        .ToList()
                        .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name })
                };

                return View(model);
            }

            return RedirectToAction("Confirm", new { id = invoice.Id });
        }

        [HttpGet]
        public ActionResult Confirm(int id)
        {
            var invoice = _db.TuitionInvoices
                .Include(x => x.Semester)
                .Include(x => x.Contract.Student)
                .FirstOrDefault(x => x.Id == id);

            if (invoice == null)
            {
                return HttpNotFound();
            }

            var model = new PaymentConfirmationViewModel
            {
                InvoiceId = invoice.Id,
                StudentFullName = invoice.Contract.Student.FullName,
                GroupName = invoice.Contract.Student.GroupName,
                ContractNumber = invoice.Contract.ContractNumber,
                SemesterName = invoice.Semester.Name,
                Amount = invoice.Amount,
                Status = invoice.Status.ToString()
            };

            return View(model);
        }

        [HttpPost]
        public ActionResult StartPayment(int invoiceId)
        {
            var invoice = _db.TuitionInvoices.Find(invoiceId);
            if (invoice == null)
            {
                return HttpNotFound();
            }

            invoice.Status = PaymentStatus.Pending;
            _db.SaveChanges();

            return RedirectToAction("Index", "Gateway", new { invoiceId = invoiceId });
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
