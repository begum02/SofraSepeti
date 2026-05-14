// ============================================================
// SubscribeController — Bülten aboneliği işlemleri
// Frontend: AJAX POST ile e-posta kaydı
// Admin: Abone listesi görüntüleme ve silme
// ============================================================

using FooderaProject.Dtos.SubscribeDto;
using FooderaProject.Services.SubscribeServices;
using Microsoft.AspNetCore.Mvc;

namespace FooderaProject.Controllers
{
    public class SubscribeController : Controller
    {
        private readonly ISubscribeService _subscribeService;

        public SubscribeController(ISubscribeService subscribeService)
        {
            _subscribeService = subscribeService;
        }

        // Admin paneli — abone listesi sayfası
        public IActionResult Index()
        {
            return View();
        }

        // Frontend'den gelen AJAX abonelik isteği — JSON yanıt döner
        [HttpPost]
        public async Task<IActionResult> SubscribePost(CreateSubscribeDto createSubscribeDto)
        {
            if (string.IsNullOrWhiteSpace(createSubscribeDto.Email))
                return Json(new { success = false, message = "Geçerli bir e-posta adresi giriniz." });

            await _subscribeService.CreateAsync(createSubscribeDto);
            return Json(new { success = true, message = "Aboneliğiniz başarıyla oluşturuldu!" });
        }

        // Admin paneli — abone silme, işlem sonrası listeye yönlendirir
        public async Task<IActionResult> Delete(string id)
        {
            await _subscribeService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
