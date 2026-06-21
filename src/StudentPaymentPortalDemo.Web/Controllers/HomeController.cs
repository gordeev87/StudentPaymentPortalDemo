using System.Web.Mvc;

namespace StudentPaymentPortalDemo.Web.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Введите логин и пароль.";
                ViewBag.Login = login;
                return View();
            }

            Session["UserLogin"] = login.Trim();
            return RedirectToAction("Index", "Payments");
        }
    }
}
