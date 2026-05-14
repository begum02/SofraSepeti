using FooderaProject.Dtos.SocialMediaDto;
using FooderaProject.Services.SocialMediaServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.Controllers
{
    public class SocialMediaController : Controller
    {
        private readonly ISocialMediaService _socialMediaService;

        public SocialMediaController(ISocialMediaService socialMediaService)
        {
            _socialMediaService = socialMediaService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSocialMediaDto createSocialMediaDto)
        {
            await _socialMediaService.CreateAsync(createSocialMediaDto);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateSocialMediaDto updateSocialMediaDto)
        {
            await _socialMediaService.UpdateAsync(updateSocialMediaDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            await _socialMediaService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
