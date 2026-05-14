// ============================================================
// Program.cs — Uygulama başlangıç noktası
// ASP.NET Core MVC + MongoDB + AutoMapper yapılandırması
// ============================================================

using AutoMapper;
using FooderaProject.Services.AboutSection1Services;
using FooderaProject.Services.AboutSection2Services;
using FooderaProject.Services.FeatureServices;
using FooderaProject.Services.StoryVideoServices;
using FooderaProject.Services.ProductServices;
using FooderaProject.Services.TestimonialServices;
using FooderaProject.Services.SSSServices;
using FooderaProject.Services.SocialMediaServices;
using FooderaProject.Services.OrderServices;
using FooderaProject.Services.SubscribeServices;

using FooderaProject.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// MVC View desteği
builder.Services.AddControllersWithViews();

// AutoMapper — Entities ↔ Dto dönüşümleri için (GeneralMapping.cs profilini tarar)
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// MongoDB bağlantısı — Singleton olarak kayıt edilir; uygulama boyunca tek bir client kullanılır
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<IDatabaseSettings>();
    return new MongoClient(settings.ConnectionString);
});

// MongoDB veritabanı nesnesi — Scoped olarak her istek için oluşturulur
builder.Services.AddScoped<IMongoDatabase>(sp =>
{
    var settings = sp.GetRequiredService<IDatabaseSettings>();
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase(settings.DatabaseName);
});

// Uygulama servisleri — Her istek için yeni instance oluşturulur (Scoped)
builder.Services.AddScoped<IFeatureService, FeatureService>();
builder.Services.AddScoped<IAboutSection1Service, AboutSection1Service>();
builder.Services.AddScoped<IAboutSection2Service, AboutSection2Service>();
builder.Services.AddScoped<IStoryVideoService, StoryVideoService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ITestimonialService, TestimonialService>();
builder.Services.AddScoped<ISSSService, SSSService>();
builder.Services.AddScoped<ISocialMediaService, SocialMediaService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ISubscribeService, SubscribeService>();

// MongoDB bağlantı ayarları — appsettings.json'daki "DatabaseSettingsKey" bölümünden okunur
builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("DatabaseSettingsKey"));

builder.Services.AddSingleton<IDatabaseSettings>(sp =>
    sp.GetRequiredService<IOptions<DatabaseSettings>>().Value);

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Varsayılan route: /Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
