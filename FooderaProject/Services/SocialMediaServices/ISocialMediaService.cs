using FooderaProject.Dtos.SocialMediaDto;

namespace FooderaProject.Services.SocialMediaServices
{
    public interface ISocialMediaService
    {
        Task<List<ResultSocialMediaDto>> GetAllAsync();
        Task<GetSocialMediaByIdDto> GetByIdAsync(string id);
        Task CreateAsync(CreateSocialMediaDto createSocialMediaDto);
        Task UpdateAsync(UpdateSocialMediaDto updateSocialMediaDto);

        Task DeleteAsync(string id);
    }
}
