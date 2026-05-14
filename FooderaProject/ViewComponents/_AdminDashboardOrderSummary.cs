using FooderaProject.Services.OrderServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminDashboardOrderSummary : ViewComponent
    {
        private readonly IOrderService _orderService;

        public _AdminDashboardOrderSummary(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var orders = await _orderService.GetAllAsync();

            ViewBag.OrderCount = orders.Count;
            ViewBag.PendingOrders = orders.Count(x => x.Status == "Pending");
            ViewBag.CompletedOrders = orders.Count(x => x.Status == "Approved");
            ViewBag.CanceledOrders = orders.Count(x => x.Status == "Cancelled");

            return View();
        }
    }
}
