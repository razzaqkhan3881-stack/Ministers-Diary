using System.Web.Mvc;
using Ministers_Diary.Models;
using Ministers_Diary.Services;

namespace Ministers_Diary.Controllers
{
    public class PAController : Controller
    {
        // GET: /PA/Dashboard
        public ActionResult Dashboard()
        {
            var model = RoleWorkflowStore.GetPaDashboard();
            return View(model);
        }

        // GET: /PA/SharedDiary
        public ActionResult SharedDiary(string day = "05")
        {
            var model = RoleWorkflowStore.GetPaSharedDiary(day);
            return View(model);
        }

        // GET: /PA/AddFreeSlots
        public ActionResult AddFreeSlots(string day = "05")
        {
            var model = RoleWorkflowStore.GetPaAddFreeSlots(day);
            return View(model);
        }

        // POST: /PA/AddFreeSlots
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddFreeSlots(PaAddFreeSlotsViewModel model, string submitAction)
        {
            if (submitAction == "add")
            {
                RoleWorkflowStore.AddPaDraftSlot(model.SelectedDay, model.StartTime, model.EndTime);
                return RedirectToAction("AddFreeSlots", new { day = model.SelectedDay });
            }

            TempData["PaMessage"] = "Free slots published to Minister's diary.";
            return RedirectToAction("SharedDiary", new { day = model.SelectedDay });
        }

        // GET: /PA/ScheduleMeeting
        public ActionResult ScheduleMeeting()
        {
            return View(new PaScheduleMeetingViewModel());
        }

        // POST: /PA/ScheduleMeeting
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ScheduleMeeting(PaScheduleMeetingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            TempData["PaMessage"] = "Meeting '" + model.MeetingTitle + "' scheduled.";
            return RedirectToAction("SharedDiary");
        }

        // GET: /PA/RequestMeeting
        public ActionResult RequestMeeting()
        {
            var model = RoleWorkflowStore.GetPaRequestMeeting();
            return View(model);
        }

        // POST: /PA/RequestMeeting
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RequestMeeting(PaRequestMeetingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.TargetFreeSlots = RoleWorkflowStore.GetPaRequestMeeting().TargetFreeSlots;
                return View(model);
            }

            RoleWorkflowStore.SendPaMeetingRequest(model);
            TempData["PaMessage"] = "Meeting request sent to " + model.TargetMinister + "'s PA.";
            return RedirectToAction("MeetingRequests", new { tab = "Sent" });
        }

        // GET: /PA/MeetingRequests
        public ActionResult MeetingRequests(string tab = "Incoming")
        {
            var model = RoleWorkflowStore.GetPaMeetingRequests(tab);
            return View(model);
        }

        // POST: /PA/UpdateRequestStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateRequestStatus(int id, string status, string tab = "Incoming")
        {
            RoleWorkflowStore.UpdatePaRequestStatus(id, status);
            return RedirectToAction("MeetingRequests", new { tab });
        }

        // GET: /PA/Reschedule/1
        public ActionResult Reschedule(int id = 1)
        {
            var model = RoleWorkflowStore.GetChangeMeeting(id);
            return View(model);
        }

        // POST: /PA/Reschedule
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reschedule(ChangeMeetingViewModel model)
        {
            WorkflowAppStore.UpdateMeetingStatus(model.MeetingId, "Changed");
            TempData["PaMessage"] = "New meeting time confirmed and attendee notified.";
            return RedirectToAction("SharedDiary");
        }

        // GET: /PA/Alerts
        public ActionResult Alerts(string filter = "All")
        {
            var model = RoleWorkflowStore.GetPaAlerts(filter);
            return View(model);
        }

        // GET: /PA/Profile
        public new ActionResult Profile()
        {
            return View(new RoleProfileViewModel
            {
                HeaderTitle = "PA Profile",
                FullName = "PA User",
                Email = "personalassistant@gov.pk",
                Role = "PA",
                NavType = "PA"
            });
        }

        // POST: /PA/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}

