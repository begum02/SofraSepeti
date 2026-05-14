namespace FooderaProject.Dtos.SocialMediaDto
{
    public class GetSocialMediaByIdDto
    {
        public string SocialMediaId { get; set; }
        public string Platform { get; set; } // Örneğin: "Facebook", "Twitter", "Instagram"

        public string Icon { get; set; } // Sosyal medya profil URL'si

        public string Url { get; set; } // Sosyal medya profil URL'si

    }
}
