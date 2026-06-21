using Microsoft.AspNetCore.Mvc;
using Axiom.BusinessLayer.Abstract;
using System.Threading.Tasks;

namespace Axiom.WebUI.ViewComponents.DefaultViewComponentPartial
{
    public class _DefaultBrandComponentPartial:ViewComponent
    {
        private readonly IBrandService _brandService;

        public _DefaultBrandComponentPartial(IBrandService brandService)
        {
            _brandService = brandService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var value= await _brandService.TGetListAsync();
            return View(value);
        }
    }
}
