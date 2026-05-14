using AutoMapper;
using FooderaProject.Dtos.TestimonialDto;
using FooderaProject.Entities;
using FooderaProject.Settings;
using MongoDB.Driver;

namespace FooderaProject.Services.TestimonialServices
{
    public class TestimonialService : ITestimonialService
    {
        private readonly IMongoCollection<Testimonial> _testimonialCollection;
        private readonly IMapper _mapper;

        public TestimonialService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _testimonialCollection = database.GetCollection<Testimonial>(databaseSettings.TestimonialCollectionName);
            _mapper = mapper;
        }

        public async Task CreateAsync(CreateTestimonialDto createTestimonialDto)
        {
            var value = _mapper.Map<Testimonial>(createTestimonialDto);

            await _testimonialCollection.InsertOneAsync(value);
        }

        public Task DeleteAsync(string id)
        {
           var result= _testimonialCollection.DeleteOneAsync(x => x.TestimonialId == id);
            return result;
        }

        public async Task<List<ResultTestimonialDto>> GetAllAsync()
        {
            var values = await _testimonialCollection
                .Find(x => true)
                .SortBy(x => x.DisplayOrder)  // ✅ DisplayOrder'a göre sırala
                .ToListAsync();
            
            return _mapper.Map<List<ResultTestimonialDto>>(values);
        }

        public async Task<GetTestimonialByIdDto> GetByIdAsync(string id)
        {
          var value=await _testimonialCollection.Find(x => x.TestimonialId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetTestimonialByIdDto>(value);
        }

        public Task UpdateAsync(UpdateTestimonialDto updateTestimonialDto)
        {
           var value= _mapper.Map<Testimonial>(updateTestimonialDto);
            var result= _testimonialCollection.FindOneAndReplaceAsync(x => x.TestimonialId == updateTestimonialDto.TestimonialId, value);
            return result;
        }
    }
}
