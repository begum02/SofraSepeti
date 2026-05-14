using FooderaProject.Dtos.SSSDto;

namespace FooderaProject.Services.SSSServices
{
    public interface ISSSService
    {
        Task<List<ResultSSSDto>> GetAllAsync();
        Task<GetSSSByIdDto> GetByIdAsync(string id);
        Task CreateAsync(CreateSSSDto createSSSDto);
        Task UpdateAsync(UpdateSSSDto updateSSSDto);
        Task DeleteAsync(string id);
    }
}
