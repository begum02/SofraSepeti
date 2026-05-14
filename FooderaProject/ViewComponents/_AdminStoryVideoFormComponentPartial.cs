using FooderaProject.Dtos.StoryVideoDto;
using FooderaProject.Services.StoryVideoServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminStoryVideoFormComponentPartial : ViewComponent
    {
        private readonly IStoryVideoService _storyVideoService;

        public _AdminStoryVideoFormComponentPartial(IStoryVideoService storyVideoService)
        {
            _storyVideoService = storyVideoService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var existingRecord = await _storyVideoService.GetAsync();
            ViewBag.HasExistingRecord = existingRecord != null && !string.IsNullOrEmpty(existingRecord.StoryVideoSectionId);

            var model = new CreateStoryVideoDto
            {
                Title = "",
                Description = "",
                VideoUrl = ""
            };

            return View(model);
        }
    }
}