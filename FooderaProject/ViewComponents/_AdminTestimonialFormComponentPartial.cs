using FooderaProject.Dtos.TestimonialDto;
using FooderaProject.Services.TestimonialServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminTestimonialFormComponentPartial : ViewComponent
    {
        private readonly ITestimonialService _testimonialService;

        public _AdminTestimonialFormComponentPartial(ITestimonialService testimonialService)
        {
            _testimonialService = testimonialService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Mevcut en yüksek DisplayOrder'ı bul
            var existing = await _testimonialService.GetAllAsync();
            var nextOrder = existing.Any() ? existing.Max(x => x.DisplayOrder) + 1 : 1;

            var model = new CreateTestimonialDto
            {
                FullName = "",
                Title = "",
                Comment = "",
                ImageUrl = "",
                DisplayOrder = nextOrder, // ✅ Otomatik sıra numarası
                IsActive = true
            };

            return View(model);
        }
    }
}
