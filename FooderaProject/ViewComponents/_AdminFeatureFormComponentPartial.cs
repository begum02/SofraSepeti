using FooderaProject.Dtos.FeatureDto;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminFeatureFormComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var model = new CreateFeatureDto
            {
                Title = "",
                Description = "",
                ImageUrl = ""
            };
            return View(model);
        }
    }
}
