using FooderaProject.Dtos.AboutItem2Dto;

namespace FooderaProject.Dtos.AboutSection2Dto
{
    public class CreateAboutSection2Dto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public List<CreateAboutItem2Dto> AboutItems2 { get; set; } = new();
    }
}