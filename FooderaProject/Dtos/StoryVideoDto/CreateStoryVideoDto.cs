namespace FooderaProject.Dtos.StoryVideoDto
{
    public class CreateStoryVideoDto
    {
 

        public string Title { get; set; }          // Büyük başlık
        public string Description { get; set; }    // Alt açıklama metni
        public string VideoUrl { get; set; }       // Watch Our Story linki

        public bool IsActive { get; set; } = true;
    }
}
