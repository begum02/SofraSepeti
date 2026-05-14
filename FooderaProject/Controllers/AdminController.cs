using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.Controllers
{
    public class AdminController: Controller
    {
            public IActionResult Index()
            {
                return View();
        }
    }
}
