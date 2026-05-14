// ============================================================
// IDatabaseSettings — MongoDB bağlantı ayarları arayüzü
// appsettings.json > "DatabaseSettingsKey" bölümüyle eşleşir
// ============================================================

namespace FooderaProject.Settings
{
    public interface IDatabaseSettings
    {
        string ConnectionString { get; set; }   // MongoDB bağlantı adresi
        string DatabaseName { get; set; }        // Kullanılacak veritabanı adı

        string AboutListCollectionName { get; set; }
        string AboutSection1CollectionName { get; set; }
        string AboutSection2CollectionName { get; set; }
        string FeatureCollectionName { get; set; }
        string ProductCollectionName { get; set; }
        string OrderCollectionName { get; set; }
        string SSSCollectionName { get; set; }
        string SubscriptionCollectionName { get; set; }
        string StoryVideoCollectionName { get; set; }
        string SocialMediaCollectionName { get; set; }
        string TestimonialCollectionName { get; set; }
    }
}
