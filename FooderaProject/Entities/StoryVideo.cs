using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FooderaProject.Entities
{
    public class StoryVideo
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string StoryVideoSectionId { get; set; }

        public string Title { get; set; }          // Büyük başlık
        public string Description { get; set; }    // Alt açıklama metni
        public string VideoUrl { get; set; }       // Watch Our Story linki

        public bool IsActive { get; set; } = true;
    }
}
