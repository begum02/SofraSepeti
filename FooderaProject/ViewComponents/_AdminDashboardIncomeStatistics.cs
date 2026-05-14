using FooderaProject.Services.OrderServices;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace FooderaProject.ViewComponents
{
    public class _AdminDashboardIncomeStatistics : ViewComponent
    {
        private readonly IOrderService _orderService;

        public _AdminDashboardIncomeStatistics(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var orders = await _orderService.GetAllAsync();

            ViewBag.TotalRevenue = orders.Sum(o => o.TotalPrice);
            ViewBag.MonthlyRevenue = orders
                .Where(o => o.OrderDate.Month == DateTime.Now.Month && o.OrderDate.Year == DateTime.Now.Year)
                .Sum(o => o.TotalPrice);
            ViewBag.WeeklyRevenue = orders
                .Where(o => o.OrderDate >= DateTime.Now.AddDays(-7))
                .Sum(o => o.TotalPrice);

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

            ViewBag.MonthlyLabels = JsonSerializer.Serialize(monthlyIncome.Select(x => x.Month));
            ViewBag.MonthlyIncomeData = JsonSerializer.Serialize(monthlyIncome.Select(x => x.Income));

            return View();
        }
    }
}