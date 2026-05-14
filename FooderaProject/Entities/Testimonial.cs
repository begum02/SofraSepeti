using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FooderaProject.Entities
{
    public class Testimonial
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string TestimonialId { get; set; }

        // Yorum metni
        public string Comment { get; set; }

        // Kişi adı
        public string FullName { get; set; }

        // Ünvan / Meslek (Web Designer gibi)
        public string Title { get; set; }

        // Profil fotoğrafı
        public string ImageUrl { get; set; }

        // Slider sıralaması
        public int DisplayOrder { get; set; }

        // Yayında mı?
        public bool IsActive { get; set; } = true;

        // Oluşturulma tarihi
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
