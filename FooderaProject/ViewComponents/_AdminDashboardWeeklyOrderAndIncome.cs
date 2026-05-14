using FooderaProject.Services.OrderServices;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace FooderaProject.ViewComponents
{
    public class _AdminDashboardWeeklyOrderAndIncome : ViewComponent
    {
        private readonly IOrderService _orderService;

        public _AdminDashboardWeeklyOrderAndIncome(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var orders = await _orderService.GetAllAsync();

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

            ViewBag.WeeklyDates = JsonSerializer.Serialize(dailyOrders.Select(x => x.Date));
            ViewBag.WeeklyOrderCounts = JsonSerializer.Serialize(dailyOrders.Select(x => x.OrderCount));
            ViewBag.WeeklyRevenueData = JsonSerializer.Serialize(dailyOrders.Select(x => x.Revenue));
            ViewBag.WeeklyTotalOrders = dailyOrders.Sum(x => x.OrderCount);
            ViewBag.WeeklyTotalRevenue = dailyOrders.Sum(x => x.Revenue);

            return View();
        }
    }
}
