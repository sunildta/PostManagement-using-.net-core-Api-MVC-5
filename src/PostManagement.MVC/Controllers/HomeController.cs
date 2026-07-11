using System.Web.Mvc;

namespace PostManagement.MVC.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Posts");
        }
    }
}
