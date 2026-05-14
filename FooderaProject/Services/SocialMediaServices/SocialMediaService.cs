using FooderaProject.Dtos.SocialMediaDto;
using FooderaProject.Entities;
using MongoDB.Driver;
using AutoMapper;
using FooderaProject.Settings;

namespace FooderaProject.Services.SocialMediaServices
{
    public class SocialMediaService : ISocialMediaService
    {
       private readonly IMongoCollection<SocialMedia> _socialMediaCollection;
       private readonly IMapper _mapper;

        public SocialMediaService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _socialMediaCollection = database.GetCollection<SocialMedia>(databaseSettings.SocialMediaCollectionName);
            _mapper = mapper;
        }

        public async Task CreateAsync(CreateSocialMediaDto createSocialMediaDto)
        {
           var value = _mapper.Map<SocialMedia>(createSocialMediaDto);
            await _socialMediaCollection.InsertOneAsync(value);
        }

        public async Task DeleteAsync(string id)
        {
          var result = await _socialMediaCollection.DeleteOneAsync(x => x.SocialMediaId == id);
        }

        public async Task<List<ResultSocialMediaDto>> GetAllAsync()
        {
            var values = await _socialMediaCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultSocialMediaDto>>(values);
        }

        public async Task<GetSocialMediaByIdDto> GetByIdAsync(string id)
        {
            var value = await _socialMediaCollection
                .Find(x => x.SocialMediaId == id)
                .FirstOrDefaultAsync();

            return _mapper.Map<GetSocialMediaByIdDto>(value);
        }

        public async Task UpdateAsync(UpdateSocialMediaDto updateSocialMediaDto)
        {
            var value = _mapper.Map<SocialMedia>(updateSocialMediaDto);
            await _socialMediaCollection.FindOneAndReplaceAsync(x => x.SocialMediaId == updateSocialMediaDto.SocialMediaId, value);
        }
    }
}
