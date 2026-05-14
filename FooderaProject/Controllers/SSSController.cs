using FooderaProject.Dtos.SSSDto;
using FooderaProject.Services.SSSServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.Controllers
{
    public class SSSController : Controller
    {
        private readonly ISSSService _sssService;

        public SSSController(ISSSService sssService)
        {
            _sssService = sssService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSSSDto createSSSDto)
        {
            await _sssService.CreateAsync(createSSSDto);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateSSSDto updateSSSDto)
        {
            await _sssService.UpdateAsync(updateSSSDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            await _sssService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
