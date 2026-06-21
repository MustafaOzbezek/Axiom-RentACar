using Microsoft.AspNetCore.Mvc;

namespace Axiom.WebUI.Controllers
{
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
