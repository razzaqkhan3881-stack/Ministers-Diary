using System.Web.Mvc;
using Ministers_Diary.Services;

namespace Ministers_Diary.Controllers
{
    public class DashboardController : Controller
    {
        // GET: /Dashboard
        public ActionResult Index()
        {
            var model = InMemoryAppStore.GetDashboardSummary();
            return View(model);
        }
    }
}

