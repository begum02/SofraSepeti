using FooderaProject.Services.FeatureServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminFeatureListComponentPartial : ViewComponent
    {
        private readonly IFeatureService _featureService;

        public _AdminFeatureListComponentPartial(IFeatureService featureService)
        {
            _featureService = featureService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _featureService.GetAllAsync();
            return View(values);
        }
    }
}
