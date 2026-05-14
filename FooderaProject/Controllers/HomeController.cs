using System.Diagnostics;
using FooderaProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.Controllers
{
    public class HomeController : Controller
    {
     

        public IActionResult Index()
        {
            return View();
        }

        
    }
}
