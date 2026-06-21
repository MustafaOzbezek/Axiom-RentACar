using Microsoft.AspNetCore.Mvc;
using Axiom.DataAccessLayer.Concreate;

namespace Axiom.WebUI.ViewComponents.DefaultViewComponentPartial
{
    public class _DefaultStatisticComponentPartial : ViewComponent
    {
        private readonly AxiomContext _context;

        public _DefaultStatisticComponentPartial(AxiomContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.v1 = _context.Cars.Count();
            ViewBag.v2 = _context.Brands.Count();
            ViewBag.v3 = _context.Customers.Count();
            ViewBag.v4 = _context.Awards.Count();
            return View();
        }
    }
}
