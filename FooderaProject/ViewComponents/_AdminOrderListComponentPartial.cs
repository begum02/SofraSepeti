using FooderaProject.Services.OrderServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminOrderListComponentPartial : ViewComponent
    {
        private readonly IOrderService _orderService;

        public _AdminOrderListComponentPartial(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _orderService.GetAllAsync();
            return View(values);
        }
    }
}
