using System.Web.Mvc;
using Ministers_Diary.Models;
using Ministers_Diary.Services;

namespace Ministers_Diary.Controllers
{
    public class MinisterController : Controller
    {
        // GET: /Minister/Dashboard
        public ActionResult Dashboard()
        {
            var model = WorkflowAppStore.GetMinisterDashboard();
            return View(model);
        }

        // GET: /Minister/AskPA
        public ActionResult AskPA()
        {
            return View(new AskPaMeetingViewModel());
        }

        // POST: /Minister/AskPA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AskPA(AskPaMeetingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            WorkflowAppStore.AddMeetingRequest(model);
            TempData["MinisterMessage"] = "Meeting request sent to your PA.";
            return RedirectToAction("Dashboard");
        }

        // GET: /Minister/MeetingDetails/1
        public ActionResult MeetingDetails(int id = 1)
        {
            var model = WorkflowAppStore.GetMeetingById(id);
            return View(model);
        }

        // POST: /Minister/UpdateMeetingStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateMeetingStatus(int id, string status)
        {
            WorkflowAppStore.UpdateMeetingStatus(id, status);
            TempData["MinisterMessage"] = "Meeting updated to " + status + ".";
            return RedirectToAction("MeetingDetails", new { id });
        }

        // GET: /Minister/Diary
        public ActionResult Diary(string day = "05")
        {
            var model = WorkflowAppStore.GetMinisterDiary(day);
            return View(model);
        }

        // GET: /Minister/FreeTime
        public ActionResult FreeTime(string filter = "All")
        {
            var model = WorkflowAppStore.GetMinisterFreeTime(filter);
            return View(model);
        }

        // GET: /Minister/ChangeMeeting/1
        public ActionResult ChangeMeeting(int id = 1)
        {
            var model = RoleWorkflowStore.GetChangeMeeting(id);
            return View(model);
        }

        // POST: /Minister/ChangeMeeting
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangeMeeting(ChangeMeetingViewModel model)
        {
            WorkflowAppStore.UpdateMeetingStatus(model.MeetingId, "Changed");
            TempData["MinisterMessage"] = "Meeting change saved. Your PA has been alerted.";
            return RedirectToAction("MeetingDetails", new { id = model.MeetingId });
        }

        // GET: /Minister/MeetingOverridden
        public ActionResult MeetingOverridden()
        {
            return View();
        }

        // GET: /Minister/InheritedMeetings
        public ActionResult InheritedMeetings()
        {
            var model = RoleWorkflowStore.GetInheritedMeetings();
            return View(model);
        }

        // POST: /Minister/UpdateInheritedMeeting
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateInheritedMeeting(int id, string status)
        {
            RoleWorkflowStore.UpdateInheritedMeeting(id, status);
            return RedirectToAction("InheritedMeetings");
        }

        // GET: /Minister/Alerts
        public ActionResult Alerts(string filter = "All")
        {
            var model = RoleWorkflowStore.GetMinisterAlerts(filter);
            return View(model);
        }

        // GET: /Minister/Profile
        public new ActionResult Profile()
        {
            return View(new RoleProfileViewModel
            {
                HeaderTitle = "Minister Profile",
                FullName = "Minister User",
                Email = "minister@gov.pk",
                Role = "Minister",
                NavType = "Minister"
            });
        }

        // POST: /Minister/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}

