using FooderaProject.Dtos.ProductDto;
using FooderaProject.Services.ProductServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // 📋 LİSTELEME
        public async Task<IActionResult> Index()
        {
            var values = await _productService.GetAllProductAsync();
            return View(values);
        }

        // ➕ OLUŞTURMA - GET
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // ➕ OLUŞTURMA - POST
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto createProductDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createProductDto);
            }

            await _productService.CreateProductAsync(createProductDto);
            return RedirectToAction("Index");
        }

        // ✏️ GÜNCELLEME - GET
        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var value = await _productService.GetProductByIdAsync(id);

            var updateDto = new UpdateProductDto
            {
                ProductId = value.ProductId,
                ProductName = value.ProductName,
                Price = value.Price,
                ImageUrl = value.ImageUrl,
               Description = value.Description
            };

            return View(updateDto);
        }

        // ✏️ GÜNCELLEME - POST
        [HttpPost]
        public async Task<IActionResult> Update(UpdateProductDto updateProductDto)
        {
            if (!ModelState.IsValid)
            {
                return View(updateProductDto);
            }

            await _productService.UpdateProductAsync(updateProductDto);
            return RedirectToAction("Index");
        }

        // 🗑️ SİLME
        public async Task<IActionResult> Delete(string id)
        {
            await _productService.DeleteProductAsync(id);
            return RedirectToAction("Index");
        }
    }
}
