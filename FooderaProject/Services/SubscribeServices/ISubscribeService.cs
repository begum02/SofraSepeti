// ============================================================
// ISubscribeService — Bülten aboneliği servis arayüzü
// Tüm CRUD operasyonlarını tanımlar
// ============================================================

using FooderaProject.Dtos.SubscribeDto;

namespace FooderaProject.Services.SubscribeServices
{
    public interface ISubscribeService
    {
        // Tüm aboneleri listeler
        Task<List<ResultSubscribeDto>> GetAllAsync();

        // Belirli bir aboneyi id ile getirir
        Task<GetSubscribeByIdDto> GetByIdAsync(string id);

        // Yeni abone kaydı oluşturur
        Task CreateAsync(CreateSubscribeDto createSubscribeDto);

        // Mevcut aboneyi günceller
        Task UpdateAsync(UpdateSubscribeDto updateSubscribeDto);

        // Aboneyi sistemden siler
        Task DeleteAsync(string id);
    }
}
