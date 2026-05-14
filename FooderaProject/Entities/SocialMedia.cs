using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FooderaProject.Entities
{
    [BsonIgnoreExtraElements]
    public class SocialMedia
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string SocialMediaId { get; set; }

        public string Platform { get; set; }

        public string Icon { get; set; }

        public string Url { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
