using FooderaProject.Dtos.AboutSection2Dto;

namespace FooderaProject.Services.AboutSection2Services
{
    public interface IAboutSection2Service
    {
            Task<ResultAboutSection2Dto> GetAsync();
            Task<GetAboutSection2ByIdDto> GetByIdAsync(string id);
    
            Task CreateAsync(CreateAboutSection2Dto createAboutSection2Dto);
    
            Task UpdateAsync(UpdateAboutSection2Dto updateAboutSection2Dto);

             Task DeleteAsync(string id);
    }
}
