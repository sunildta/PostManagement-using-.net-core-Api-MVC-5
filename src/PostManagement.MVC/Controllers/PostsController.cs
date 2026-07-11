using System.Threading.Tasks;
using System.Web.Mvc;
using PostManagement.MVC.Models;
using PostManagement.MVC.Services;

namespace PostManagement.MVC.Controllers
{
    public class PostsController : Controller
    {
        private readonly ApiClientService _apiClient = new ApiClientService();

        [HttpGet]
        public async Task<ActionResult> Index()
        {
            if (!SessionTokenStore.IsAuthenticated)
                return RedirectToLogin();

            var result = await _apiClient.GetPostsAsync();
            if (!result.Success)
                ViewBag.ErrorMessage = result.Message;

            return View(result.Data ?? new PostViewModel[0]);
        }

        [HttpGet]
        public async Task<ActionResult> Details(int id)
        {
            if (!SessionTokenStore.IsAuthenticated)
                return RedirectToLogin();

            var result = await _apiClient.GetPostAsync(id);
            if (!result.Success || result.Data == null)
                return HttpNotFound(result.Message);

            return View(result.Data);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (!SessionTokenStore.IsAuthenticated)
                return RedirectToLogin();

            return View(new PostFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(PostFormViewModel model)
        {
            if (!SessionTokenStore.IsAuthenticated)
                return RedirectToLogin();

            if (!ModelState.IsValid)
                return View(model);

            var result = await _apiClient.CreatePostAsync(model);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            if (!SessionTokenStore.IsAuthenticated)
                return RedirectToLogin();

            var result = await _apiClient.GetPostAsync(id);
            if (!result.Success || result.Data == null)
                return HttpNotFound(result.Message);

            if (!CanManage(result.Data))
                return new HttpUnauthorizedResult("Only the post owner or an Admin can edit this post.");

            return View(new PostFormViewModel
            {
                Id = result.Data.Id,
                Title = result.Data.Title,
                Content = result.Data.Content
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(PostFormViewModel model)
        {
            if (!SessionTokenStore.IsAuthenticated)
                return RedirectToLogin();

            if (!ModelState.IsValid)
                return View(model);

            var result = await _apiClient.UpdatePostAsync(model);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction("Details", new { id = model.Id });
        }

        [HttpGet]
        public async Task<ActionResult> Delete(int id)
        {
            if (!SessionTokenStore.IsAuthenticated)
                return RedirectToLogin();

            var result = await _apiClient.GetPostAsync(id);
            if (!result.Success || result.Data == null)
                return HttpNotFound(result.Message);

            if (!CanManage(result.Data))
                return new HttpUnauthorizedResult("Only the post owner or an Admin can delete this post.");

            return View(result.Data);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            if (!SessionTokenStore.IsAuthenticated)
                return RedirectToLogin();

            var result = await _apiClient.DeletePostAsync(id);
            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction("Details", new { id = id });
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction("Index");
        }

        private ActionResult RedirectToLogin()
        {
            return RedirectToAction("Login", "Account", new { returnUrl = Request.RawUrl });
        }

        private static bool CanManage(PostViewModel post)
        {
            var session = SessionTokenStore.Current;
            return session != null && (post.AuthorId == session.UserId || (session.Role ?? "").ToLowerInvariant() == "admin");
        }
    }
}
