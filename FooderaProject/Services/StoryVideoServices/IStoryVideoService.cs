using FooderaProject.Dtos.StoryVideoDto;

namespace FooderaProject.Services.StoryVideoServices
{
    public interface IStoryVideoService
    {
       Task<ResultStoryVideoDto> GetAsync();
        Task<GetStoryVideoByIdDto> GetByIdAsync(string id);
        Task CreateAsync(CreateStoryVideoDto createStoryVideoDto);
        Task UpdateAsync(UpdateStoryVideoDto updateStoryVideoDto);
        Task DeleteAsync(string id);
    }
}
