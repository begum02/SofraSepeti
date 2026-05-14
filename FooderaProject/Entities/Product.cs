using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FooderaProject.Entities
{
    public class Product
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; }

        public string ProductName { get; set; }   // Ürün adı
        public decimal Price { get; set; }        // Ürün fiyatı
        public decimal OldPrice { get; set; }     // Eski fiyat (indirimli ürünler için)
        public int totalTime { get; set; }        // Ürün hazırlanma süresi (dakika cinsinden)
        public string ImageUrl { get; set; }      // Ürün görseli
        public string Description { get; set; }   // Ürün açıklaması

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Oluşturulma tarihi
        public bool IsActive { get; set; } = true;


    }
}
