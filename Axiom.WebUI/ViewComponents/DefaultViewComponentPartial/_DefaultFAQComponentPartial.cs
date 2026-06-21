using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Axiom.DataAccessLayer.Concreate;
using System.Threading.Tasks;

namespace Axiom.WebUI.ViewComponents.DefaultViewComponentPartial
{
    public class _DefaultFAQComponentPartial:ViewComponent
    {
        private readonly AxiomContext _context;

        public _DefaultFAQComponentPartial(AxiomContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var value = await _context.FAQs.Take(6).ToListAsync();
            return View(value);
        }
    }
}
