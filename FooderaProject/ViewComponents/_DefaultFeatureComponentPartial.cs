using FooderaProject.Services.FeatureServices;
using Microsoft.AspNetCore.Mvc;
using FooderaProject.Dtos.FeatureDto;

namespace FooderaProject.ViewComponents
{
    public class _DefaultFeatureComponentPartial : ViewComponent
    {
        private readonly IFeatureService _featureService;

        public _DefaultFeatureComponentPartial(IFeatureService featureService)
        {
            _featureService = featureService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var value = await _featureService.GetAsync();

            // 🔥 NULL KORUMA
            if (value == null)
            {
                value= new ResultFeatureDto(); // boş obje
            }

            return View(value);
        }
    }
}