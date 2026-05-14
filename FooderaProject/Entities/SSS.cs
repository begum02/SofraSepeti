using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FooderaProject.Entities
{
    public class SSS
    {

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string FaqId { get; set; }

        // Soru başlığı
        public string Question { get; set; }

        // Soru cevabı
        public string Answer { get; set; }

        // Yayında mı? (Admin panelden pasif yapılabilir)
        public bool IsActive { get; set; } = true;

        // Sitede hangi sırada görünecek?
        public int DisplayOrder { get; set; }

        // Oluşturulma tarihi
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastUpdatedAt { get; set;   } = DateTime.UtcNow;

        
    }
}
