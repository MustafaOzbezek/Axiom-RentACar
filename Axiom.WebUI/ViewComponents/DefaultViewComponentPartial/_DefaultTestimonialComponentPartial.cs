using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Axiom.DataAccessLayer.Concreate;

namespace Axiom.WebUI.ViewComponents.DefaultViewComponentPartial
{
    public class _DefaultTestimonialComponentPartial:ViewComponent
    {
        private readonly AxiomContext _axiomContext;

        public _DefaultTestimonialComponentPartial(AxiomContext axiomContext)
        {
            _axiomContext = axiomContext;
        }

        public async Task< IViewComponentResult > InvokeAsync()
        {
            var value= await _axiomContext.Testimonials.Take(3).ToListAsync();
            return View(value);
        }
    }
}
