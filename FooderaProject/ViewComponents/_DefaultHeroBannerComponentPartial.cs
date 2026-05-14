using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class DefaultHeroBannerComponentPartialViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}