using FooderaProject.Dtos.StoryVideoDto;
using FooderaProject.Services.StoryVideoServices;
        using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.Controllers
{
    public class StoryVideoController : Controller
    {
        private readonly IStoryVideoService _storyVideoService;

        public StoryVideoController(IStoryVideoService storyVideoService)
        {
            _storyVideoService = storyVideoService;
        }

        // 📋 LİSTELEME + CREATE FORMU
        public async Task<IActionResult> Index()
        {
            var value = await _storyVideoService.GetAsync();
            return View(value);
        }

        // ➕ OLUŞTURMA - POST
        [HttpPost]
        public async Task<IActionResult> Create(CreateStoryVideoDto createStoryVideoDto)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }

            // Önce mevcut kaydı sil (eğer varsa)
            var existing = await _storyVideoService.GetAsync();
            if (existing != null && !string.IsNullOrEmpty(existing.StoryVideoSectionId))
            {
                await _storyVideoService.DeleteAsync(existing.StoryVideoSectionId);
            }

            await _storyVideoService.CreateAsync(createStoryVideoDto);
            return RedirectToAction("Index");
        }

        // ✏️ GÜNCELLEME - GET (Index üzerinden form ile yapılıyor)
        [HttpGet]
        public IActionResult Update(string id)
        {
            return RedirectToAction("Index");
        }

        // ✏️ GÜNCELLEME - POST
        [HttpPost]
        public async Task<IActionResult> Update(UpdateStoryVideoDto updateStoryVideoDto)
        {
            if (!ModelState.IsValid)
            {
                return View(updateStoryVideoDto);
            }

            await _storyVideoService.UpdateAsync(updateStoryVideoDto);
            return RedirectToAction("Index");
        }

        // 🗑️ SİLME
        public async Task<IActionResult> Delete(string id)
        {
            await _storyVideoService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
