using FooderaProject.Dtos.AboutItem2Dto;
using FooderaProject.Dtos.AboutSection2Dto;
using FooderaProject.Services.AboutSection2Services;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminAboutSection2FormComponentPartial : ViewComponent
    {
        private readonly IAboutSection2Service _aboutSection2Service;

        public _AdminAboutSection2FormComponentPartial(IAboutSection2Service aboutSection2Service)
        {
            _aboutSection2Service = aboutSection2Service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewBag.HasExistingRecord = false;

            var model = new CreateAboutSection2Dto
            {
                Title = "",
                Description = "",
                ImageUrl = "",
                AboutItems2 = new List<CreateAboutItem2Dto>
                {
                    new CreateAboutItem2Dto(),
                    new CreateAboutItem2Dto(),
                    new CreateAboutItem2Dto()
                }
            };

            return View(model);
        }
    }
}