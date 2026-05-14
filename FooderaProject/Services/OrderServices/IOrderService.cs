using FooderaProject.Dtos.OrderDto;

namespace FooderaProject.Services.OrderServices
{
    public interface IOrderService
    {
            Task<List<ResultOrderDto>> GetAllAsync();
            Task<GetOrderByIdDto> GetByIdAsync(string id);
    
            Task CreateAsync(CreateOrderDto createOrderDto);
    
            Task UpdateAsync(UpdateOrderDto updateOrderDto);

                Task DeleteAsync(string id);

            Task SetPricesAsync(string id, decimal unitPrice, decimal totalPrice);
    }
}
