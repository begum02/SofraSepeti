using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminSidebarComponentPartial: ViewComponent
    {
            public IViewComponentResult Invoke()
            {
                return View();
        }
    }
}
