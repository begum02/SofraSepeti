using FooderaProject.Dtos.FeatureDto;

namespace FooderaProject.Services.FeatureServices
{
    public interface IFeatureService
    {
        Task<List<ResultFeatureDto>> GetAllAsync();
        Task<ResultFeatureDto> GetAsync();
        Task<GetFeatureByIdDto> GetByIdAsync(string id);
        Task CreateAsync(CreateFeatureDto createFeatureDto);
        Task UpdateAsync(UpdateFeatureDto updateFeatureDto);
        Task DeleteAsync(string id);
    }
}
