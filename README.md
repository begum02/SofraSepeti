# Foodera Project

ASP.NET Core 8.0 MVC ve MongoDB ile geliştirilmiş yemek/restoran yönetim uygulaması.

## Teknolojiler

- **Backend:** ASP.NET Core 8.0 MVC
- **Veritabanı:** MongoDB (MongoDB.Driver 3.7.1)
- **Mapping:** AutoMapper 12.0.1
- **Frontend:** HTML, CSS, JavaScript (Admin Template)

## Özellikler

- Ürün yönetimi (listeleme, ekleme, güncelleme, silme)
- Hakkımızda bölümü yönetimi
- SSS (Sık Sorulan Sorular) yönetimi
- Müşteri yorumları (Testimonial) yönetimi
- Özellikler (Features) yönetimi
- Sosyal medya bağlantıları yönetimi
- Sipariş yönetimi
- Abone yönetimi
- Hikaye videosu yönetimi
- Admin paneli ve istatistik dashboard

## Kurulum

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [MongoDB](https://www.mongodb.com/try/download/community) (yerel veya MongoDB Atlas)

### Adımlar

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/begum02/Akademikmongodb.git
   cd Akademikmongodb
   ```

2. `appsettings.json` içinde MongoDB bağlantı bilgilerini güncelleyin:
   ```json
   {
     "DatabaseSettings": {
       "ConnectionString": "mongodb://localhost:27017",
       "DatabaseName": "FooderaDb"
     }
   }
   ```

3. Uygulamayı çalıştırın:
   ```bash
   dotnet run --project FooderaProject
   ```

4. Tarayıcıda açın: `https://localhost:7196`

## Proje Yapısı

```
FooderaProject/
├── Controllers/        # MVC controller sınıfları
├── Dtos/               # Veri transfer nesneleri
├── Entities/           # MongoDB koleksiyon modelleri
├── Services/           # İş mantığı ve veri erişim katmanı
├── ViewComponents/     # Yeniden kullanılabilir view bileşenleri
├── Views/              # Razor view dosyaları
└── wwwroot/            # Statik dosyalar (CSS, JS, görseller)
```
