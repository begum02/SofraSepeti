using FooderaProject.Dtos.ProductDto;
using FooderaProject.Services.ProductServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminProductFormComponentPartial : ViewComponent
    {
        private readonly IProductService _productService;

        public _AdminProductFormComponentPartial(IProductService productService)
        {
            _productService = productService;
        }

        public IViewComponentResult Invoke()
        {
            var model = new CreateProductDto
            {
                ProductName = "",
                Price = 0,
                OldPrice = 0,
                totalTime = 0,
                ImageUrl = "",
                Description = "",
                IsActive = true
            };

            return View(model);
        }
    }
}
