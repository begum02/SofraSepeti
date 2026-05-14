using AutoMapper;
using FooderaProject.Dtos.SSSDto;
using FooderaProject.Entities;
using FooderaProject.Settings;
using MongoDB.Driver;

namespace FooderaProject.Services.SSSServices
{
    public class SSSService : ISSSService
    {
        private readonly IMongoCollection<SSS> _sSSCollection;
        private readonly IMapper _mapper;
        

        public SSSService(IMapper mapper,IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _sSSCollection = database.GetCollection<SSS>(databaseSettings.SSSCollectionName);

            _mapper = mapper;
             
        }
        public async   Task CreateAsync(CreateSSSDto createSSSDto)
        {
            var value = _mapper.Map<SSS>(createSSSDto);
            await _sSSCollection.InsertOneAsync(value);

        }

        public async Task DeleteAsync(string id)
        {
            await _sSSCollection.DeleteOneAsync(x => x.FaqId == id);

        }

        public async  Task<List<ResultSSSDto>> GetAllAsync()
        {
            var values = await _sSSCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultSSSDto>>(values);

        }

        public async Task<GetSSSByIdDto> GetByIdAsync(string id)
        {
            var value = await _sSSCollection.Find(x => x.FaqId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetSSSByIdDto>(value);

        }

        public async  Task UpdateAsync(UpdateSSSDto updateSSSDto)
        {
            var value = _mapper.Map<SSS>(updateSSSDto);
            await _sSSCollection.FindOneAndReplaceAsync(x => x.FaqId == updateSSSDto.FaqId, value);


        }
    }
}
