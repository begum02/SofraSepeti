using FooderaProject.Services.ProductServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminProductListComponentPartial : ViewComponent
    {
        private readonly IProductService _productService;

        public _AdminProductListComponentPartial(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _productService.GetAllProductAsync();
            return View(values);
        }
    }
}
