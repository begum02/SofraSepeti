using FooderaProject.Dtos.SSSDto;
using FooderaProject.Services.SSSServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminSSSFormComponentPartial : ViewComponent
    {
        private readonly ISSSService _sssService;

        public _AdminSSSFormComponentPartial(ISSSService sssService)
        {
            _sssService = sssService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var existing = await _sssService.GetAllAsync();
            var nextOrder = existing.Any() ? existing.Max(x => x.DisplayOrder) + 1 : 1;

            var model = new CreateSSSDto
            {
                Question = "",
                Answer = "",
                IsActive = true,
                DisplayOrder = nextOrder
            };

            return View(model);
        }
    }
}
