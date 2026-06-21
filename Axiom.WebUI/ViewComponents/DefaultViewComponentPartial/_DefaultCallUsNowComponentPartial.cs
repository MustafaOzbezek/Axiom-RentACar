using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Axiom.DataAccessLayer.Concreate;
using System.Threading.Tasks;

namespace Axiom.WebUI.ViewComponents.DefaultViewComponentPartial
{
    public class _DefaultCallUsNowComponentPartial:ViewComponent
    {
        private readonly AxiomContext _context;

        public _DefaultCallUsNowComponentPartial(AxiomContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var value= await _context.Contacts.Take(1).ToListAsync();
            return View(value);
        }
    }
}
