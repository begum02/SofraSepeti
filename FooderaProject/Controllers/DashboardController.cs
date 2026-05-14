using FooderaProject.Services.ProductServices;
using FooderaProject.Services.TestimonialServices;
using FooderaProject.Services.SSSServices;
using FooderaProject.Services.SocialMediaServices;
using FooderaProject.Services.OrderServices;
using FooderaProject.Services.SubscribeServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IProductService _productService;
        private readonly ITestimonialService _testimonialService;
        private readonly ISSSService _sssService;
        private readonly ISocialMediaService _socialMediaService;
        private readonly IOrderService _orderService;
        private readonly ISubscribeService _subscribeService;

        public DashboardController(
            IProductService productService,
            ITestimonialService testimonialService,
            ISSSService sssService,
            ISocialMediaService socialMediaService,
            IOrderService orderService,
            ISubscribeService subscribeService)
        {
            _productService = productService;
            _testimonialService = testimonialService;
            _sssService = sssService;
            _socialMediaService = socialMediaService;
            _orderService = orderService;
            _subscribeService = subscribeService;
        }

        // 📊 Dashboard Ana Sayfa
        public async Task<IActionResult> Index()
        {
            // 📊 STATUS STATISTICS - Temel İstatistikler
            var products = await _productService.GetAllProductAsync();
            var orders = await _orderService.GetAllAsync();
            var subscribers = await _subscribeService.GetAllAsync();
            var testimonials = await _testimonialService.GetAllAsync();

            ViewBag.ProductCount = products.Count;
            ViewBag.OrderCount = orders.Count;
            ViewBag.SubscribeCount = subscribers.Count;
            ViewBag.TestimonialCount = testimonials.Count;

            // 📈 INCOME STATISTICS - Gelir İstatistikleri
            var totalRevenue =orders.Sum(order => order.TotalPrice);
            var monthlyRevenue = orders
                .Where(order => order.OrderDate.Month == DateTime.Now.Month && order.OrderDate.Year == DateTime.Now.Year)
                .Sum(order => order.TotalPrice);
            var weeklyRevenue = orders
                .Where(order => order.OrderDate >= DateTime.Now.AddDays(-7))
                .Sum(order => order.TotalPrice);

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.MonthlyRevenue = monthlyRevenue;
            ViewBag.WeeklyRevenue = weeklyRevenue;

            // 📊 WEEKLY ORDER AND INCOME - Haftalık Sipariş ve Gelir (Son 7 Gün)
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => DateTime.Now.AddDays(-i).Date)
                .OrderBy(d => d)
                .ToList();

            var dailyOrders = last7Days.Select(date => new
            {
                Date = date.ToString("dd/MM"),
                OrderCount = orders.Count(o => o.OrderDate.Date == date),
                Revenue = orders.Where(o => o.OrderDate.Date == date).Sum(o => o.TotalPrice)
            }).ToList();

            ViewBag.WeeklyDates = System.Text.Json.JsonSerializer.Serialize(dailyOrders.Select(x => x.Date));
            ViewBag.WeeklyOrderCounts = System.Text.Json.JsonSerializer.Serialize(dailyOrders.Select(x => x.OrderCount));
            ViewBag.WeeklyRevenueData = System.Text.Json.JsonSerializer.Serialize(dailyOrders.Select(x => x.Revenue));

            // ✅ HAFTALIK TOPLAM EKLEYİN
            ViewBag.WeeklyTotalOrders = dailyOrders.Sum(x => x.OrderCount);
            ViewBag.WeeklyTotalRevenue = dailyOrders.Sum(x => x.Revenue);

            // 📦 ORDER SUMMARY - Sipariş Özeti
            var pendingOrders = orders.Count(x => x.Status == "Pending");
            var completedOrders = orders.Count(x => x.Status == "Approved");
            var canceledOrders = orders.Count(x => x.Status == "Cancelled");

            ViewBag.PendingOrders = pendingOrders;
            ViewBag.CompletedOrders = completedOrders;
            ViewBag.CanceledOrders = canceledOrders;

            // 📈 PRODUCT CHART DATA - Ürün İstatistikleri
            var activeProducts = products.Count(x => x.IsActive);
            var inactiveProducts = products.Count(x => !x.IsActive);

            ViewBag.ActiveProducts = activeProducts;
            ViewBag.InactiveProducts = inactiveProducts;

            // 📊 MONTHLY INCOME TREND - Aylık Gelir Trendi (Son 12 Ay)
            var last12Months = Enumerable.Range(0, 12)
                .Select(i => DateTime.Now.AddMonths(-i))
                .OrderBy(d => d)
                .ToList();

            var monthlyIncome = last12Months.Select(month => new
            {
                Month = month.ToString("MMM"),
                Income = orders
                    .Where(o => o.OrderDate.Month == month.Month && o.OrderDate.Year == month.Year)
                    .Sum(o => o.TotalPrice)
            }).ToList();

            ViewBag.MonthlyLabels = System.Text.Json.JsonSerializer.Serialize(monthlyIncome.Select(x => x.Month));
            ViewBag.MonthlyIncomeData = System.Text.Json.JsonSerializer.Serialize(monthlyIncome.Select(x => x.Income));

            return View();
        }
    }
}