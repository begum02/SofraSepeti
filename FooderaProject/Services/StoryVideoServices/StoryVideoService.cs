        using AutoMapper;
using FooderaProject.Dtos.StoryVideoDto;
using FooderaProject.Entities;
using MongoDB.Driver;

namespace FooderaProject.Services.StoryVideoServices
{
    public class StoryVideoService : IStoryVideoService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<StoryVideo> _storyVideoCollection;

        public StoryVideoService(IMapper mapper, IMongoDatabase database)
        {
            _mapper = mapper;
            _storyVideoCollection = database.GetCollection<StoryVideo>("StoryVideo");
        }

        // ✅ SADECE 1 KAYIT OLUŞTURULABİLİR
        public async Task CreateAsync(CreateStoryVideoDto createStoryVideoDto)
        {
            var exists = await _storyVideoCollection
                .Find(x => true)
                .AnyAsync();

            if (exists)
            {
               throw new InvalidOperationException("Sadece bir StoryVideo kaydı oluşturulabilir.");
            }

            var value = _mapper.Map<StoryVideo>(createStoryVideoDto);
            await _storyVideoCollection.InsertOneAsync(value);
        }

        // ✅ TEK KAYIT GETİR - NULL KONTROLÜ EKLENDİ
        public async Task<ResultStoryVideoDto> GetAsync()
        {
            var value = await _storyVideoCollection
                .Find(x => true)
                .FirstOrDefaultAsync();

            // 🔥 Eğer kayıt yoksa boş bir DTO döndür
            if (value == null)
            {
                return new ResultStoryVideoDto
                {
                    Title = "Henüz video eklenmedi",
                    Description = "Lütfen yönetim panelinden video ekleyin.",
                    VideoUrl = "#"
                };
            }

            return _mapper.Map<ResultStoryVideoDto>(value);
        }

        // ✅ ID'YE GÖRE GETİR
        public async Task<GetStoryVideoByIdDto> GetByIdAsync(string id)
        {
            var value = await _storyVideoCollection
                .Find(x => x.StoryVideoSectionId == id)
                .FirstOrDefaultAsync();

            return _mapper.Map<GetStoryVideoByIdDto>(value);
        }

        // ❗ UPDATE (İSTERSEN KULLAN)
        public async Task UpdateAsync(UpdateStoryVideoDto updateStoryVideoDto)
        {
            var value = _mapper.Map<StoryVideo>(updateStoryVideoDto);

            await _storyVideoCollection.ReplaceOneAsync(
                x => x.StoryVideoSectionId == updateStoryVideoDto.StoryVideoSectionId,
                value
            );
        }

        // ✅ SİL → SONRA YENİ KAYIT AÇILABİLİR
        public async Task DeleteAsync(string id)
        {
            await _storyVideoCollection
                .DeleteOneAsync(x => x.StoryVideoSectionId == id);
        }
    }
}