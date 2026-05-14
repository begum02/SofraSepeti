using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FooderaProject.Entities
{
    public class Order
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string OrderId { get; set; }

        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string MobileNo { get; set; }

        // Sadece ProductId tutuyoruz (Doğru yöntem ✔)
        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; }

        // ✅ SİPARİŞ ANINDAKI FİYAT (Snapshot)
        public int Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; } // Sipariş anındaki ürün fiyatı
        public decimal TotalPrice { get; set; } // Quantity * UnitPrice

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pending";
        public bool IsActive { get; set; } = true;
    }
}
