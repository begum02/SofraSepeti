namespace FooderaProject.Dtos.FeatureDto
{
    public class GetFeatureByIdDto

    {
        public string FeatureId { get; set; }

        // Feature başlığı (örneğin: "Hızlı Teslimat", "Güvenli Ödeme")
        public string Title { get; set; }

        // Feature açıklaması (detaylı bilgi metni)
        public string Description { get; set; }

        // Feature'a ait görselin URL adresi
        public string ImageUrl { get; set; }
    }
}
