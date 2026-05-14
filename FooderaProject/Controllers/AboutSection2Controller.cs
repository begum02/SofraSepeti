using FooderaProject.Dtos.AboutSection2Dto;
using FooderaProject.Services.AboutSection2Services;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.Controllers
{
    public class AboutSection2Controller : Controller
    {
        private readonly IAboutSection2Service _aboutSection2Service;

        public AboutSection2Controller(IAboutSection2Service aboutSection2Service)
        {
            _aboutSection2Service = aboutSection2Service;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _aboutSection2Service.GetAsync();
            return View(values);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAboutSection2Dto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _aboutSection2Service.CreateAsync(dto);

          return  RedirectToAction("Index");
  
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateAboutSection2Dto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _aboutSection2Service.UpdateAsync(dto);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            await _aboutSection2Service.DeleteAsync(id);

            return RedirectToAction("Index");
        }
    }
}