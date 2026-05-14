using FooderaProject.Dtos.OrderDto;
using FooderaProject.Services.OrderServices;
using FooderaProject.Services.ProductServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;

        public OrderController(IOrderService orderService, IProductService productService)
        {
            _orderService = orderService;
            _productService = productService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderDto createOrderDto)
        {
            createOrderDto.Status = "Pending";

            var product = await _productService.GetProductByIdAsync(createOrderDto.ProductId);
            if (product != null)
            {
                createOrderDto.UnitPrice = product.Price;
                createOrderDto.TotalPrice = product.Price * createOrderDto.Quantity;
            }

            await _orderService.CreateAsync(createOrderDto);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateOrderDto updateOrderDto)
        {
            await _orderService.UpdateAsync(updateOrderDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            await _orderService.DeleteAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Diagnose()
        {
            var orders = await _orderService.GetAllAsync();
            var products = await _productService.GetAllProductAsync();
            var result = new
            {
                OrderCount = orders.Count,
                ProductCount = products.Count,
                Products = products.Select(p => new { p.ProductId, p.ProductName, p.Price }),
                Orders = orders.Select(o => new
                {
                    o.OrderId,
                    o.CustomerName,
                    o.ProductId,
                    o.Quantity,
                    o.UnitPrice,
                    o.TotalPrice,
                    o.Status,
                    OrderDate = o.OrderDate.ToString("yyyy-MM-dd HH:mm:ss")
                })
            };
            return Json(result);
        }

        public async Task<IActionResult> RecalculateAllPrices()
        {
            var orders = await _orderService.GetAllAsync();
            foreach (var order in orders.Where(o => o.TotalPrice == 0 && !string.IsNullOrEmpty(o.ProductId)))
            {
                var product = await _productService.GetProductByIdAsync(order.ProductId);
                if (product != null && product.Price > 0)
                {
                    var qty = order.Quantity > 0 ? order.Quantity : 1;
                    await _orderService.SetPricesAsync(order.OrderId, product.Price, product.Price * qty);
                }
            }
            return RedirectToAction("Index");
        }
    }
}
