using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FooderaProject.Entities
{
    public class AboutSection1
    {

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string AboutSection1Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;


    }
}
