using System.Web.Mvc;
using System.Web.Security;
using Ministers_Diary.Models;
using Ministers_Diary.Services;

namespace Ministers_Diary.Controllers
{
    public class AdminController : Controller
    {
        // GET: /Admin/Users
        public ActionResult Users(string search = "", string status = "All", string role = "All roles")
        {
            var model = new UserListViewModel
            {
                SearchQuery = search,
                StatusFilter = string.IsNullOrWhiteSpace(status) ? "All" : status,
                RoleFilter = string.IsNullOrWhiteSpace(role) ? "All roles" : role,
                Users = InMemoryAppStore.GetUsers(search, status, role)
            };

            return View(model);
        }

        // GET: /Admin/AddUser
        public ActionResult AddUser()
        {
            var model = new UserFormViewModel
            {
                AvailableRoles = InMemoryAppStore.GetRoleSelectList(),
                AvailableMinisters = InMemoryAppStore.GetMinisterSelectList()
            };
            return View(model);
        }

        // POST: /Admin/AddUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddUser(UserFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableRoles = InMemoryAppStore.GetRoleSelectList();
                model.AvailableMinisters = InMemoryAppStore.GetMinisterSelectList();
                return View(model);
            }

            InMemoryAppStore.AddUser(model);
            TempData["SuccessMessage"] = "User account created successfully.";
            return RedirectToAction("Users");
        }

        // GET: /Admin/EditUser/1
        public ActionResult EditUser(int id)
        {
            var user = InMemoryAppStore.GetUserById(id);
            if (user == null)
            {
                return RedirectToAction("Users");
            }

            var model = new UserFormViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                AssignedMinister = user.AssignedMinister,
                IsActive = user.IsActive,
                Password = user.Password,
                AvailableRoles = InMemoryAppStore.GetRoleSelectList(),
                AvailableMinisters = InMemoryAppStore.GetMinisterSelectList()
            };

            return View(model);
        }

        // POST: /Admin/EditUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditUser(UserFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableRoles = InMemoryAppStore.GetRoleSelectList();
                model.AvailableMinisters = InMemoryAppStore.GetMinisterSelectList();
                return View(model);
            }

            InMemoryAppStore.UpdateUser(model);
            TempData["SuccessMessage"] = "User account updated successfully.";
            return RedirectToAction("Users");
        }

        // POST: /Admin/ToggleStatus/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleStatus(int id, string search = "", string status = "All", string role = "All roles")
        {
            InMemoryAppStore.ToggleUserStatus(id);
            return RedirectToAction("Users", new { search, status, role });
        }

        // GET: /Admin/Profile
        public new ActionResult Profile()
        {
            var model = InMemoryAppStore.GetAdminProfile();
            return View(model);
        }

        // POST: /Admin/EditProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProfile(string fullName, string email)
        {
            InMemoryAppStore.UpdateAdminProfile(fullName, email);
            TempData["ProfileMessage"] = "Profile updated successfully.";
            return RedirectToAction("Profile");
        }

        // POST: /Admin/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(string currentPassword, string newPassword)
        {
            TempData["ProfileMessage"] = "Password changed successfully.";
            return RedirectToAction("Profile");
        }

        // POST: /Admin/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Login");
        }

        // ==================== MINISTER CHANGEOVER ====================
        // GET: /Admin/MinisterTransition
        public ActionResult MinisterTransition(int step = 1)
        {
            var model = WorkflowAppStore.GetTransition(step);
            return View(model);
        }

        // POST: /Admin/DeactivateMinister
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeactivateMinister(string endDate, string reason)
        {
            WorkflowAppStore.DeactivateOutgoingMinister(endDate, reason);
            return RedirectToAction("MinisterTransition", new { step = 2 });
        }

        // POST: /Admin/SaveIncomingMinister
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveIncomingMinister(MinisterTransitionViewModel model)
        {
            WorkflowAppStore.SaveIncomingMinister(model);
            return RedirectToAction("SetupDiary", new { step = 1 });
        }

        // ==================== SET UP NEW DIARY ====================
        // GET: /Admin/SetupDiary
        public ActionResult SetupDiary(int step = 1, string search = "")
        {
            var model = WorkflowAppStore.GetSetupDiary(step, search);
            return View(model);
        }

        // POST: /Admin/SelectPa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SelectPa(int selectedPaId)
        {
            WorkflowAppStore.SelectPa(selectedPaId);
            return RedirectToAction("SetupDiary", new { step = 2 });
        }

        // POST: /Admin/SaveSecretariat
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveSecretariat(int[] selectedStaffIds, FormCollection form)
        {
            var perms = new System.Collections.Generic.Dictionary<int, string>();
            foreach (var key in form.AllKeys)
            {
                if (key != null && key.StartsWith("perm_"))
                {
                    int id;
                    if (int.TryParse(key.Substring(5), out id))
                    {
                        perms[id] = form[key];
                    }
                }
            }
            WorkflowAppStore.UpdateSecretariatPermissions(selectedStaffIds, perms);
            return RedirectToAction("SetupDiary", new { step = 3 });
        }

        // POST: /Admin/CreateDiary
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateDiary()
        {
            return RedirectToAction("SetupDiary", new { step = 4 });
        }

        // ==================== FUTURE APPOINTMENTS & AUDIT ====================
        // GET: /Admin/FutureAppointments
        public ActionResult FutureAppointments(string status = "All")
        {
            var model = WorkflowAppStore.GetFutureAppointments(status);
            return View(model);
        }

        // POST: /Admin/UpdateAppointments
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateAppointments(int[] selectedIds, string actionType, string status = "All")
        {
            if (!string.IsNullOrWhiteSpace(actionType))
            {
                WorkflowAppStore.UpdateFutureAppointmentsStatus(selectedIds, actionType);
            }
            return RedirectToAction("FutureAppointments", new { status });
        }

        // GET: /Admin/AuditLog
        public ActionResult AuditLog(string search = "", string category = "All")
        {
            var model = WorkflowAppStore.GetAuditLog(search, category);
            return View(model);
        }
    }
}

