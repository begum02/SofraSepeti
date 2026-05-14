using FooderaProject.Services.TestimonialServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.ViewComponents
{
    public class _AdminTestimonialListComponentPartial : ViewComponent
    {
        private readonly ITestimonialService _testimonialService;

        public _AdminTestimonialListComponentPartial(ITestimonialService testimonialService)
        {
            _testimonialService = testimonialService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _testimonialService.GetAllAsync();
            return View(values);
        }
    }
}
