using Microsoft.AspNetCore.Mvc;

namespace JobTrack.Controllers
{
    public class ApplicationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
