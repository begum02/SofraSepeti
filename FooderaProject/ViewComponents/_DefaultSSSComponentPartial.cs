using FooderaProject.Services.SSSServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace FooderaProject.ViewComponents
{
    public class _DefaultSSSComponentPartial: ViewComponent
    {
        private readonly ISSSService _sSSService;
        public _DefaultSSSComponentPartial(ISSSService sSSService)
        {
           _sSSService= sSSService;

        }

        public async Task<IViewComponentResult> InvokeAsync()
        {     
            var values =await  _sSSService.GetAllAsync();
            var list = values.Take(3).ToList();

            return View(values);
        }
    }
}
