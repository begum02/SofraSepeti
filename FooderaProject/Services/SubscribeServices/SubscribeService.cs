// ============================================================
// SubscribeService — Bülten aboneliği iş mantığı
// MongoDB'ye doğrudan bağlanır, AutoMapper ile DTO dönüşümü yapar
// ============================================================

using AutoMapper;
using FooderaProject.Dtos.SubscribeDto;
using FooderaProject.Entities;
using FooderaProject.Settings;
using MongoDB.Driver;

namespace FooderaProject.Services.SubscribeServices
{
    public class SubscribeService : ISubscribeService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Subscribe> _subscribeCollection;

        public SubscribeService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _subscribeCollection = database.GetCollection<Subscribe>(databaseSettings.SubscriptionCollectionName);
            _mapper = mapper;
        }

        // Yeni abone ekler — DTO'yu Entity'ye çevirerek MongoDB'ye yazar
        public async Task CreateAsync(CreateSubscribeDto createSubscribeDto)
        {
            var value = _mapper.Map<Subscribe>(createSubscribeDto);
            await _subscribeCollection.InsertOneAsync(value);
        }

        // Id'ye göre tek kayıt siler
        public async Task DeleteAsync(string id)
        {
            await _subscribeCollection.DeleteOneAsync(x => x.SubscribeId == id);
        }

        // Tüm aboneleri getirir — sonucu ResultSubscribeDto listesine dönüştürür
        public async Task<List<ResultSubscribeDto>> GetAllAsync()
        {
            var values = await _subscribeCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultSubscribeDto>>(values);
        }

        // Tek abone getirir — bulunamazsa null döner
        public async Task<GetSubscribeByIdDto> GetByIdAsync(string id)
        {
            var value = await _subscribeCollection.Find(x => x.SubscribeId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetSubscribeByIdDto>(value);
        }

        // Mevcut abonenin tüm alanlarını günceller (FindOneAndReplace)
        public async Task UpdateAsync(UpdateSubscribeDto updateSubscribeDto)
        {
            var value = _mapper.Map<Subscribe>(updateSubscribeDto);
            await _subscribeCollection.FindOneAndReplaceAsync(x => x.SubscribeId == updateSubscribeDto.SubscribeId, value);
        }
    }
}
