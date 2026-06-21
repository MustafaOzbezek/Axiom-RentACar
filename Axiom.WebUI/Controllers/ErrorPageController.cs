using Microsoft.AspNetCore.Mvc;

namespace Axiom.WebUI.Controllers
{
    public class ErrorPageController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
