using System.Web.Mvc;
using MvcOnlineTicariOtomasyon.Helpers;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize] // login şart
    public class DashboardController : Controller
    {
        [Authorize]
        public ActionResult Index()
        {
            return View(); // otomatik view oluşturacak
        }
    }
}
