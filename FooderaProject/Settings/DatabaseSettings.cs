// ============================================================
// DatabaseSettings — IDatabaseSettings'in somut implementasyonu
// appsettings.json'dan Options pattern ile otomatik doldurulur
// ============================================================

namespace FooderaProject.Settings
{
    public class DatabaseSettings : IDatabaseSettings
    {
        public string ConnectionString { get; set; }
        public string DatabaseName { get; set; }

        // MongoDB koleksiyon adları — appsettings.json ile eşleşmeli
        public string AboutListCollectionName { get; set; }
        public string AboutSection1CollectionName { get; set; }
        public string AboutSection2CollectionName { get; set; }
        public string FeatureCollectionName { get; set; }
        public string ProductCollectionName { get; set; }
        public string OrderCollectionName { get; set; }
        public string SSSCollectionName { get; set; }
        public string SubscriptionCollectionName { get; set; }
        public string StoryVideoCollectionName { get; set; }
        public string SocialMediaCollectionName { get; set; }
        public string TestimonialCollectionName { get; set; }
    }
}
