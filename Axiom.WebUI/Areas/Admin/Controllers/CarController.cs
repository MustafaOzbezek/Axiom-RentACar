using Microsoft.AspNetCore.Mvc;

namespace Axiom.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CarController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
