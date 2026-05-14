using FooderaProject.Dtos.FeatureDto;
using FooderaProject.Services.FeatureServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.Controllers
{
    public class FeatureController : Controller
    {
        private readonly IFeatureService _featureService;

        public FeatureController(IFeatureService featureService)
        {
            _featureService = featureService;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _featureService.GetAllAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateFeatureDto createFeatureDto)
        {
            if (!ModelState.IsValid)
                return View(createFeatureDto);

            await _featureService.CreateAsync(createFeatureDto);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var value = await _featureService.GetByIdAsync(id);
            var updateDto = new UpdateFeatureDto
            {
                FeatureId = value.FeatureId,
                Title = value.Title,
                Description = value.Description,
                ImageUrl = value.ImageUrl
            };
            return View(updateDto);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateFeatureDto updateFeatureDto)
        {
            if (!ModelState.IsValid)
                return View(updateFeatureDto);

            await _featureService.UpdateAsync(updateFeatureDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            await _featureService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
