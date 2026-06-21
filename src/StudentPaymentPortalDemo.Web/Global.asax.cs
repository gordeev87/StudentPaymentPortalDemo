using System.Data.Entity;
using System.Web.Mvc;
using System.Web.Routing;
using StudentPaymentPortalDemo.Web.Data;

namespace StudentPaymentPortalDemo.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            Database.SetInitializer(new PaymentPortalDbInitializer());
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}
