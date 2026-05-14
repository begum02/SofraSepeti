using FooderaProject.Services.SocialMediaServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminSocialMediaListComponentPartial : ViewComponent
    {
        private readonly ISocialMediaService _socialMediaService;

        public _AdminSocialMediaListComponentPartial(ISocialMediaService socialMediaService)
        {
            _socialMediaService = socialMediaService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _socialMediaService.GetAllAsync();
            return View(values);
        }
    }
}
