using Microsoft.AspNetCore.Mvc;

namespace Axiom.WebUI.ViewComponents.DefaultViewComponentPartial
{
    public class DefaultStepsComponentPartial: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
