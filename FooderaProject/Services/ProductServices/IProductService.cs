using FooderaProject.Dtos.ProductDto;

namespace FooderaProject.Services.ProductServices
{
    public interface IProductService
    {
        Task<List<ResultProductDto>> GetAllProductAsync();
        Task CreateProductAsync(CreateProductDto createproductDto);
        Task UpdateProductAsync(UpdateProductDto updateproductDto);
        Task DeleteProductAsync(string id);
        Task<GetProductByIdDto> GetProductByIdAsync(string id);
    }
}
