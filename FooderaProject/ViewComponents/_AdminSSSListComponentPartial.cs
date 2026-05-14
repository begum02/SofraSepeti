using FooderaProject.Services.SSSServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminSSSListComponentPartial : ViewComponent
    {
        private readonly ISSSService _sssService;

        public _AdminSSSListComponentPartial(ISSSService sssService)
        {
            _sssService = sssService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _sssService.GetAllAsync();
            return View(values);
        }
    }
}
