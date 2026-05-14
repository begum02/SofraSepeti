using FooderaProject.Dtos.SocialMediaDto;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminSocialMediaFormComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var model = new CreateSocialMediaDto();
            return View(model);
        }
    }
}
