using Microsoft.AspNetCore.Mvc;

namespace Axiom.WebUI.ViewComponents.DefaultViewComponentPartial
{
    public class _DefaultHeadComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
