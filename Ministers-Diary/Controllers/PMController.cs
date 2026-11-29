using System.Web.Mvc;
using Ministers_Diary.Models;
using Ministers_Diary.Services;

namespace Ministers_Diary.Controllers
{
    public class PMController : Controller
    {
        // GET: /PM/Dashboard
        public ActionResult Dashboard()
        {
            var model = RoleWorkflowStore.GetPmDashboard();
            return View(model);
        }

        // GET: /PM/CreateCabinet
        public ActionResult CreateCabinet()
        {
            return View(new PmCreateCabinetViewModel());
        }

        // POST: /PM/CreateCabinet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCabinet(PmCreateCabinetViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var newId = RoleWorkflowStore.CreateCabinetMeeting(model);
            TempData["PmMessage"] = "Cabinet meeting created. Overridden ministers and PAs have been alerted.";
            return RedirectToAction("CabinetDetails", new { id = newId });
        }

        // GET: /PM/CabinetDetails/1
        public ActionResult CabinetDetails(int id = 1)
        {
            var model = RoleWorkflowStore.GetCabinetDetails(id);
            return View(model);
        }

        // GET: /PM/Profile
        public new ActionResult Profile()
        {
            return View(new RoleProfileViewModel
            {
                HeaderTitle = "PM Profile",
                FullName = "PM User",
                Email = "pm@gov.pk",
                Role = "Prime Minister",
                NavType = "PM"
            });
        }

        // POST: /PM/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}

