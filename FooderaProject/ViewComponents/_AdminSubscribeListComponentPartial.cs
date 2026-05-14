using FooderaProject.Services.SubscribeServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminSubscribeListComponentPartial : ViewComponent
    {
        private readonly ISubscribeService _subscribeService;

        public _AdminSubscribeListComponentPartial(ISubscribeService subscribeService)
        {
            _subscribeService = subscribeService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _subscribeService.GetAllAsync();
            return View(values);
        }
    }
}
