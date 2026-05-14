
using FooderaProject.Dtos.OrderDto;
using FooderaProject.Entities;
using AutoMapper;
using MongoDB.Driver;
using FooderaProject.Settings;

namespace FooderaProject.Services.OrderServices
{
    public class OrderService : IOrderService
    {
        private readonly IMongoCollection<Order> _orderCollection;  
        private readonly IMapper _mapper;
    
            public OrderService(IMapper mapper, IDatabaseSettings databaseSettings)
            {
                var client = new MongoClient(databaseSettings.ConnectionString);
                var database = client.GetDatabase(databaseSettings.DatabaseName);
                _orderCollection = database.GetCollection<Order>(databaseSettings.OrderCollectionName);
                _mapper = mapper;
    }
    
        public async  Task CreateAsync(CreateOrderDto createOrderDto)
        {
            var value = _mapper.Map<Order>(createOrderDto);
            await _orderCollection.InsertOneAsync(value);
        }

        public  async Task DeleteAsync(string id)
        {
            await _orderCollection.DeleteOneAsync(order => order.OrderId == id);

        }

        public async Task<List<ResultOrderDto>> GetAllAsync()
        {
            var orders = await  _orderCollection.Find(order => true).ToListAsync();
            return _mapper.Map<List<ResultOrderDto>>(orders);
        }

        public async Task<GetOrderByIdDto> GetByIdAsync(string id)
        {
           var order = await _orderCollection.Find(order => order.OrderId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetOrderByIdDto>(order);
        }

        public async Task SetPricesAsync(string id, decimal unitPrice, decimal totalPrice)
        {
            var update = Builders<Order>.Update
                .Set(o => o.UnitPrice, unitPrice)
                .Set(o => o.TotalPrice, totalPrice);
            await _orderCollection.UpdateOneAsync(o => o.OrderId == id, update);
        }

        public async Task UpdateAsync(UpdateOrderDto updateOrderDto)
        {
            var existing = await _orderCollection
                .Find(o => o.OrderId == updateOrderDto.OrderId)
                .FirstOrDefaultAsync();

            if (existing == null) return;

            var value = _mapper.Map<Order>(updateOrderDto);

            // Fiyat, miktar ve tarih alanlarını koru
            value.UnitPrice = existing.UnitPrice;
            value.TotalPrice = existing.TotalPrice;
            value.Quantity = existing.Quantity;
            value.OrderDate = existing.OrderDate;

            await _orderCollection.FindOneAndReplaceAsync(
                order => order.OrderId == updateOrderDto.OrderId, value);
        }


    }
}
