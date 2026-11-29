using System.Web.Mvc;
using Ministers_Diary.Models;
using Ministers_Diary.Services;

namespace Ministers_Diary.Controllers
{
    public class SecretariatController : Controller
    {
        // GET: /Secretariat/Dashboard
        public ActionResult Dashboard()
        {
            var model = SecretariatStore.GetDashboard();
            return View(model);
        }

        // GET: /Secretariat/Schedule
        public ActionResult Schedule(string status = "All")
        {
            var model = SecretariatStore.GetSchedule(status);
            return View(model);
        }

        // GET: /Secretariat/MeetingDetails/1
        public ActionResult MeetingDetails(int id = 1)
        {
            var model = SecretariatStore.GetMeetingById(id);
            return View(model);
        }

        // GET: /Secretariat/Alerts
        public ActionResult Alerts(string filter = "All")
        {
            var model = SecretariatStore.GetAlerts(filter);
            return View(model);
        }

        // GET: /Secretariat/Profile
        public new ActionResult Profile()
        {
            return View(new RoleProfileViewModel
            {
                HeaderTitle = "Staff Profile",
                FullName = "Staff User",
                Email = "secretariat@gov.pk",
                Role = "Secretariat",
                NavType = "Secretariat"
            });
        }

        // POST: /Secretariat/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}

