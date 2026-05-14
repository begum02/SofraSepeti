using FooderaProject.Services.StoryVideoServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminStoryVideoListComponentPartial : ViewComponent
    {
        private readonly IStoryVideoService _storyVideoService;

        public _AdminStoryVideoListComponentPartial(IStoryVideoService storyVideoService)
        {
            _storyVideoService = storyVideoService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var value = await _storyVideoService.GetAsync();
            return View(value);
        }
    }
}
