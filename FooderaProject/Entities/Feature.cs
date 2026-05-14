

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FooderaProject.Entities
{
    public class Feature
    {
        // Bu alan MongoDB'deki primary key (benzersiz kimlik) alanıdır
        [BsonId]

        // FeatureId string olarak tutulsa da MongoDB tarafında ObjectId tipinde saklanacağını belirtir
        [BsonRepresentation(BsonType.ObjectId)]
        public string FeatureId { get; set; }

        // Feature başlığı (örneğin: "Hızlı Teslimat", "Güvenli Ödeme")
        public string Title { get; set; }

        // Feature açıklaması (detaylı bilgi metni)
        public string Description { get; set; }

        // Feature'a ait görselin URL adresi
        public string ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

    }
}
