using FooderaProject.Dtos.AboutItem2Dto;

namespace FooderaProject.Dtos.AboutSection2Dto
{
    public class UpdateAboutSection2Dto
    {
        public string AboutSection2Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public List<UpdateAboutItem2Dto> AboutItems2 { get; set; } = new();
    }
}