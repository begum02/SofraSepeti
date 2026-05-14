using FooderaProject.Services.AboutSection1Services;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _DefaultAboutSection1ComponentPartial: ViewComponent
    {
        private readonly IAboutSection1Service _aboutSection1Service;
        public _DefaultAboutSection1ComponentPartial(IAboutSection1Service aboutSection1Service)
        {
            _aboutSection1Service = aboutSection1Service;

        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var value = await _aboutSection1Service.GetAsync();
            return View(value);


        }
    }
}