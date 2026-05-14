using FooderaProject.Services.AboutSection2Services;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _DefaultAboutSection2ComponentPartial : ViewComponent
    {
        private readonly IAboutSection2Service _aboutSection2Service;

        public _DefaultAboutSection2ComponentPartial(IAboutSection2Service aboutSection2Service)
        {
            _aboutSection2Service = aboutSection2Service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {

            var value = await _aboutSection2Service.GetAsync();
            return View(value);
        }
    }
}