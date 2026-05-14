using FooderaProject.Dtos.AboutSection1Dto;
using FooderaProject.Settings;
using FooderaProject.Entities;
using AutoMapper;
using MongoDB.Driver;

namespace FooderaProject.Services.AboutSection1Services
{
    public class AboutSection1Service : IAboutSection1Service
    {
        private readonly IMongoCollection<AboutSection1> _aboutSection1Collection;
        private readonly IMapper _mapper;

        public AboutSection1Service(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _aboutSection1Collection = database.GetCollection<AboutSection1>(databaseSettings.AboutSection1CollectionName);
            _mapper = mapper;
        }
        public async Task CreateAsync(CreateAboutSection1Dto createAboutSection1Dto)
        {
          var value = _mapper.Map<AboutSection1>(createAboutSection1Dto);
        await _aboutSection1Collection.InsertOneAsync(value);


        }

        public async Task DeleteAsync(string id)
        {
            await _aboutSection1Collection.DeleteOneAsync(x => x.AboutSection1Id == id);

        }

        public async Task<ResultAboutSection1Dto> GetAsync()
        {
          var value= await _aboutSection1Collection.Find(x=>true).FirstOrDefaultAsync();
            return _mapper.Map<ResultAboutSection1Dto>(value);


        }

        public async  Task<GetAboutSection1ByIdDto> GetByIdAsync(string id)
        {
            var value = await _aboutSection1Collection.Find(x => x.AboutSection1Id == id).FirstOrDefaultAsync();
            return _mapper.Map<GetAboutSection1ByIdDto>(value);


        }

        public async Task UpdateAsync(UpdateAboutSection1Dto updateAboutSection1Dto)
        {
            var value = _mapper.Map<AboutSection1>(updateAboutSection1Dto);
            await _aboutSection1Collection.FindOneAndReplaceAsync(x => x.AboutSection1Id == updateAboutSection1Dto.AboutSection1Id, value);

        }
    }
}
