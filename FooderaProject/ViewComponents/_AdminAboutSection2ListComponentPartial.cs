using FooderaProject.Dtos.AboutSection2Dto;
using FooderaProject.Services.AboutSection2Services;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminAboutSection2ListComponentPartial : ViewComponent
    {
        private readonly IAboutSection2Service _aboutSection2Service;

        public _AdminAboutSection2ListComponentPartial(IAboutSection2Service aboutSection2Service)
        {
            _aboutSection2Service = aboutSection2Service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            ResultAboutSection2Dto value = await _aboutSection2Service.GetAsync();

            return View(value);
        }
    }
}