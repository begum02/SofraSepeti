using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FooderaProject.Entities
{
    public class Subscribe
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string SubscribeId { get; set; }

        // Abone olan kişinin e-posta adresi
        public string Email { get; set; }

        // Abonelik aktif mi? (Unsubscribe olursa false yapılır)
        public bool IsActive { get; set; } = true;

        // Double opt-in (mail doğrulama) kullanacaksan
        public bool IsConfirmed { get; set; } = false;

        // Abonelik zamanı
        public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;

    }
}
