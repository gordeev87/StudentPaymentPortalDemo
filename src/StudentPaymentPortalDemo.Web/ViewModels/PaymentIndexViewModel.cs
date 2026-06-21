using System.Collections.Generic;
using System.Web.Mvc;

namespace StudentPaymentPortalDemo.Web.ViewModels
{
    public class PaymentIndexViewModel
    {
        public int? SelectedSemesterId { get; set; }
        public IEnumerable<SelectListItem> Semesters { get; set; }
        public string Message { get; set; }
    }
}
