using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Axiom.DataAccessLayer.Concreate;
using System.Threading.Tasks;

namespace Axiom.WebUI.ViewComponents.DefaultViewComponentPartial
{
    public class _DefaultFooterComponentPartial: ViewComponent
    {
        private readonly AxiomContext _context;

        public _DefaultFooterComponentPartial(AxiomContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _context.Contacts.ToListAsync();
            return View(values);
        }
    }
}
