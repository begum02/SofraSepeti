using FooderaProject.Services.OrderServices;
using FooderaProject.Services.ProductServices;
using FooderaProject.Services.SubscribeServices;
using FooderaProject.Services.TestimonialServices;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace FooderaProject.ViewComponents
{
    public class _AdminDashboardStatusStatistics : ViewComponent
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly ISubscribeService _subscribeService;
        private readonly ITestimonialService _testimonialService;

        public _AdminDashboardStatusStatistics(
            IProductService productService,
            IOrderService orderService,
            ISubscribeService subscribeService,
            ITestimonialService testimonialService)
        {
            _productService = productService;
            _orderService = orderService;
            _subscribeService = subscribeService;
            _testimonialService = testimonialService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var products = await _productService.GetAllProductAsync();
            var orders = await _orderService.GetAllAsync();
            var subscribers = await _subscribeService.GetAllAsync();
            var testimonials = await _testimonialService.GetAllAsync();

            ViewBag.ProductCount = products.Count;
            ViewBag.ActiveProducts = products.Count(x => x.IsActive);
            ViewBag.InactiveProducts = products.Count(x => !x.IsActive);

            ViewBag.OrderCount = orders.Count;
            ViewBag.CompletedOrders = orders.Count(x => x.Status == "Approved");
            ViewBag.PendingOrders = orders.Count(x => x.Status == "Pending");

            ViewBag.SubscribeCount = subscribers.Count;
            ViewBag.TestimonialCount = testimonials.Count;

            var last7Days = Enumerable.Range(0, 7)
                .Select(i => DateTime.Now.AddDays(-i).Date)
                .OrderBy(d => d)
                .ToList();

            ViewBag.WeeklyDates = JsonSerializer.Serialize(last7Days.Select(d => d.ToString("dd/MM")));
            ViewBag.WeeklyOrderCounts = JsonSerializer.Serialize(
                last7Days.Select(date => orders.Count(o => o.OrderDate.Date == date)));

            return View();
        }
    }
}
