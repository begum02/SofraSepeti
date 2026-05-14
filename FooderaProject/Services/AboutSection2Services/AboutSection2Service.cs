using FooderaProject.Dtos.AboutItem2Dto;
using FooderaProject.Dtos.AboutSection2Dto;
using FooderaProject.Entities;
using FooderaProject.Settings;
using MongoDB.Driver;

namespace FooderaProject.Services.AboutSection2Services
{
    public class AboutSection2Service : IAboutSection2Service
    {
        private readonly IMongoCollection<AboutSection2> _aboutSection2Collection;

        public AboutSection2Service(IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);

            _aboutSection2Collection =
                database.GetCollection<AboutSection2>(
                    databaseSettings.AboutSection2CollectionName
                );
        }

        public async Task CreateAsync(CreateAboutSection2Dto dto)
        {
            var value = new AboutSection2
            {
                Title = dto.Title,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                IsActive = true,
                AboutItems2 = dto.AboutItems2.Select(x => new AboutItem2
                {
                    AboutItem2Id = Guid.NewGuid().ToString(),
                    Title = x.Title,
                    IsActive = true
                }).ToList()
            };

            await _aboutSection2Collection.InsertOneAsync(value);
        }

        public async Task DeleteAsync(string id)
        {
            await _aboutSection2Collection.DeleteOneAsync(
                x => x.AboutSection2Id == id
            );
        }

        public async Task<ResultAboutSection2Dto> GetAsync()
        {
            var value = await _aboutSection2Collection
                .Find(x => true)
                .FirstOrDefaultAsync();

            if (value == null)
                return null;

            return new ResultAboutSection2Dto
            {
                AboutSection2Id = value.AboutSection2Id,
                Title = value.Title,
                Description = value.Description,
                ImageUrl = value.ImageUrl,
                IsActive = value.IsActive,
                AboutItems2 = value.AboutItems2.Select(x => new ResultAboutItem2Dto
                {
                    AboutItem2Id = x.AboutItem2Id,
                    Title = x.Title,
                    IsActive = x.IsActive
                }).ToList()
            };
        }

        public async Task<GetAboutSection2ByIdDto> GetByIdAsync(string id)
        {
            var value = await _aboutSection2Collection
                .Find(x => x.AboutSection2Id == id)
                .FirstOrDefaultAsync();

            if (value == null)
                return null;

            return new GetAboutSection2ByIdDto
            {
                AboutSection2Id = value.AboutSection2Id,
                Title = value.Title,
                Description = value.Description,
                ImageUrl = value.ImageUrl,
                AboutItems2 = value.AboutItems2.Select(x => new ResultAboutItem2Dto
                {
                    AboutItem2Id = x.AboutItem2Id,
                    Title = x.Title,
                    IsActive = x.IsActive
                }).ToList()
            };
        }

        public async Task UpdateAsync(UpdateAboutSection2Dto dto)
        {
            var value = new AboutSection2
            {
                AboutSection2Id = dto.AboutSection2Id,
                Title = dto.Title,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                IsActive = true,
                AboutItems2 = dto.AboutItems2.Select(x => new AboutItem2
                {
                    AboutItem2Id = string.IsNullOrEmpty(x.AboutItem2Id)
                        ? Guid.NewGuid().ToString()
                        : x.AboutItem2Id,
                    Title = x.Title,
                    IsActive = true
                }).ToList()
            };

            await _aboutSection2Collection.ReplaceOneAsync(
                x => x.AboutSection2Id == dto.AboutSection2Id,
                value
            );
        }
    }
}