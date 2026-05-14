using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _DefaultHeadComponentPartial: ViewComponent
    {
            public IViewComponentResult Invoke()
            {
                return View();
        }
    }
}
