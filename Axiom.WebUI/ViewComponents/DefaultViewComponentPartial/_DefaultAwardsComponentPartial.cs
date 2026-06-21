using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Axiom.DataAccessLayer.Concreate;

namespace Axiom.WebUI.ViewComponents.DefaultViewComponentPartial
{
    public class _DefaultAwardsComponentPartial : ViewComponent
    {
        private readonly AxiomContext _context;

        public _DefaultAwardsComponentPartial(AxiomContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var value = await _context.Awards
                .Take(3)
                .ToListAsync();

            return View(value);
        }
    }
}
