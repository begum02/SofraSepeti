using FooderaProject.Dtos.AboutSection1Dto;
using FooderaProject.Services.AboutSection1Services;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminAboutSection1FormComponentPartial : ViewComponent
    {
        private readonly IAboutSection1Service _aboutSection1Service;

        public _AdminAboutSection1FormComponentPartial(IAboutSection1Service aboutSection1Service)
        {
            _aboutSection1Service = aboutSection1Service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Mevcut kaydı kontrol et
            var existingRecord = await _aboutSection1Service.GetAsync();

            // Eğer kayıt varsa, uyarı göster
            ViewBag.HasExistingRecord = existingRecord != null && !string.IsNullOrEmpty(existingRecord.AboutSection1Id);

            // Boş bir DTO döndür (form için)
            var model = new CreateAboutSection1Dto
            {
                Title = "",
                Description = "",
                ImageUrl = ""
            };

            return View(model);
        }
    }
}
