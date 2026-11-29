using System.Web.Mvc;
using System.Web.Security;
using Ministers_Diary.Models;

namespace Ministers_Diary.Controllers
{
    public class LoginController : Controller
    {
        // GET: /Login
        public ActionResult Index()
        {
            return View(new LoginViewModel
            {
                Email = "minister@gov.pk",
                RememberMe = true
            });
        }

        // POST: /Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Role-based routing for official government accounts
            var email = model.Email.Trim();
            Session["UserEmail"] = email;

            if (model.RememberMe)
            {
                FormsAuthentication.SetAuthCookie(email, true);
            }

            if ((email.IndexOf("secretariat", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                 email.IndexOf("staff", System.StringComparison.OrdinalIgnoreCase) >= 0) &&
                email.IndexOf("admin", System.StringComparison.OrdinalIgnoreCase) < 0)
            {
                Session["UserRole"] = "Secretariat";
                return RedirectToAction("Dashboard", "Secretariat");
            }

            if (email.IndexOf("pm", System.StringComparison.OrdinalIgnoreCase) >= 0 &&
                email.IndexOf("admin", System.StringComparison.OrdinalIgnoreCase) < 0)
            {
                Session["UserRole"] = "Prime Minister";
                return RedirectToAction("Dashboard", "PM");
            }

            if ((email.StartsWith("pa", System.StringComparison.OrdinalIgnoreCase) ||
                 email.IndexOf("assistant", System.StringComparison.OrdinalIgnoreCase) >= 0) &&
                email.IndexOf("admin", System.StringComparison.OrdinalIgnoreCase) < 0)
            {
                Session["UserRole"] = "PA";
                return RedirectToAction("Dashboard", "PA");
            }

            if (email.IndexOf("minister", System.StringComparison.OrdinalIgnoreCase) >= 0 &&
                email.IndexOf("admin", System.StringComparison.OrdinalIgnoreCase) < 0)
            {
                Session["UserRole"] = "Minister";
                return RedirectToAction("Dashboard", "Minister");
            }

            Session["UserRole"] = "Admin";
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
