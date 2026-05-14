using FooderaProject.Dtos.AboutSection1Dto;
using FooderaProject.Services.AboutSection1Services;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.Controllers
{
    public class AboutSection1Controller : Controller
    {
        private readonly IAboutSection1Service _aboutSection1Service;

        public AboutSection1Controller(IAboutSection1Service aboutSection1Service)
        {
            _aboutSection1Service = aboutSection1Service;
        }

        // 📋 LİSTELEME + CREATE FORMU (Aynı Sayfa)
        public async Task<IActionResult> Index()
        {
            var value = await _aboutSection1Service.GetAsync();
            return View(value);
        }

        // ➕ OLUŞTURMA - POST
        [HttpPost]
        public async Task<IActionResult> Create(CreateAboutSection1Dto createAboutSection1Dto)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }

            // Önce mevcut kaydı sil (eğer varsa)
            var existing = await _aboutSection1Service.GetAsync();
            if (existing != null && !string.IsNullOrEmpty(existing.AboutSection1Id))
            {
                await _aboutSection1Service.DeleteAsync(existing.AboutSection1Id);
            }

            // Yeni kaydı ekle
            await _aboutSection1Service.CreateAsync(createAboutSection1Dto);
            return RedirectToAction("Index");
        }

        // ✏️ GÜNCELLEME - GET
        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var value = await _aboutSection1Service.GetByIdAsync(id);
            
            var updateDto = new UpdateAboutSection1Dto
            {
                AboutSection1Id = value.AboutSection1Id,
                Title = value.Title,
                Description = value.Description,
                ImageUrl = value.ImageUrl
            };

            return View(updateDto);
        }

        // ✏️ GÜNCELLEME - POST
        [HttpPost]
        public async Task<IActionResult> Update(UpdateAboutSection1Dto updateAboutSection1Dto)
        {
            if (!ModelState.IsValid)
            {
                return View(updateAboutSection1Dto);
            }

            await _aboutSection1Service.UpdateAsync(updateAboutSection1Dto);
            return RedirectToAction("Index");
        }

        // 🗑️ SİLME
        public async Task<IActionResult> Delete(string id)
        {
            await _aboutSection1Service.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
