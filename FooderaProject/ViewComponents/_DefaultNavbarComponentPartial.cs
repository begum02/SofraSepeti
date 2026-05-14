using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _DefaultNavbarComponentPartial: ViewComponent
    {
            public IViewComponentResult Invoke()
            {
                return View();
        }
    }
}
