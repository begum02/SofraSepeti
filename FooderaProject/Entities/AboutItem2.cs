using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FooderaProject.Entities
{
    public class AboutItem2
    {
        public string AboutItem2Id { get; set; } = Guid.NewGuid().ToString();

        public string Title { get; set; }

        public bool IsActive { get; set; } = true;


    }
}
