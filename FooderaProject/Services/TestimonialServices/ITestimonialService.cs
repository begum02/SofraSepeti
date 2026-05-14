using FooderaProject.Dtos.TestimonialDto;

namespace FooderaProject.Services.TestimonialServices
{
    public interface ITestimonialService
    {
        Task<List<ResultTestimonialDto>> GetAllAsync();
        Task<GetTestimonialByIdDto> GetByIdAsync(string id);
        Task CreateAsync(CreateTestimonialDto createTestimonialDto);
        Task UpdateAsync(UpdateTestimonialDto updateTestimonialDto);

        Task DeleteAsync(string id);
    }
}
