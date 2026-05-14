using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FooderaProject.Dtos.OrderDto
{
    public class CreateOrderDto
    {
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string MobileNo { get; set; }
        public string ProductId { get; set; }
        
        public int Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
