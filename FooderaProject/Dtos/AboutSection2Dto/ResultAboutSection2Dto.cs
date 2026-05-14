using FooderaProject.Dtos.AboutItem2Dto;

namespace FooderaProject.Dtos.AboutSection2Dto
{
    public class ResultAboutSection2Dto
    {
        public string AboutSection2Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public List<ResultAboutItem2Dto> AboutItems2 { get; set; } = new();

        public bool IsActive { get; set; }
    }
}