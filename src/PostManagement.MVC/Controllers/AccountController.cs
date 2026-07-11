using System.Threading.Tasks;
using System.Web.Mvc;
using PostManagement.MVC.Models;
using PostManagement.MVC.Services;

namespace PostManagement.MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiClientService _apiClient = new ApiClientService();

        [HttpGet]
        public ActionResult Register()
        {
            if (SessionTokenStore.IsAuthenticated)
                return RedirectToAction("Index", "Posts");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _apiClient.RegisterAsync(model);
            if (!result.Success || result.Data == null)
            {
                ModelState.AddModelError("", result.Message);
                return View(model);
            }

            SessionTokenStore.Save(result.Data);
            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction("Index", "Posts");
        }

        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            if (SessionTokenStore.IsAuthenticated)
                return RedirectToAction("Index", "Posts");

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }

            var result = await _apiClient.LoginAsync(model);
            if (!result.Success || result.Data == null)
            {
                ModelState.AddModelError("", result.Message);
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }

            SessionTokenStore.Save(result.Data);
            TempData["SuccessMessage"] = result.Message;

            if (Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Posts");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Logout()
        {
            var session = SessionTokenStore.Current;
            if (session != null)
                await _apiClient.LogoutAsync(session.RefreshToken);

            SessionTokenStore.Clear();
            TempData["SuccessMessage"] = "You have been logged out.";
            return RedirectToAction("Index", "Posts");
        }
    }
}
