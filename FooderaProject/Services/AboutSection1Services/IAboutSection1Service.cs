using FooderaProject.Dtos.AboutSection1Dto;

namespace FooderaProject.Services.AboutSection1Services
{
    public interface IAboutSection1Service
    {
        Task<ResultAboutSection1Dto> GetAsync();
        Task<GetAboutSection1ByIdDto> GetByIdAsync(string id);

        Task CreateAsync(CreateAboutSection1Dto createAboutSection1Dto);

        Task UpdateAsync(UpdateAboutSection1Dto updateAboutSection1Dto);

        Task DeleteAsync(string id);
    }
}
