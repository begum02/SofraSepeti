// ============================================================
// GeneralMapping — AutoMapper profil tanımları
// Her entity için Create/Update/GetById/Result DTO eşlemeleri
// ReverseMap() ile çift yönlü dönüşüm sağlanır
// ============================================================

using AutoMapper;
using FooderaProject.Entities;
using FooderaProject.Dtos.AboutSection1Dto;
using FooderaProject.Dtos.AboutSection2Dto;
using FooderaProject.Dtos.FeatureDto;
using FooderaProject.Dtos.OrderDto;
using FooderaProject.Dtos.ProductDto;
using FooderaProject.Dtos.TestimonialDto;
using FooderaProject.Dtos.SocialMediaDto;
using FooderaProject.Dtos.SSSDto;
using FooderaProject.Dtos.StoryVideoDto;
using FooderaProject.Dtos.AboutItem2Dto;
using FooderaProject.Dtos.SubscribeDto;

namespace FooderaProject.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            // Hakkımızda Bölüm 1
            CreateMap<AboutSection1, CreateAboutSection1Dto>().ReverseMap();
            CreateMap<AboutSection1, UpdateAboutSection1Dto>().ReverseMap();
            CreateMap<AboutSection1, GetAboutSection1ByIdDto>().ReverseMap();
            CreateMap<AboutSection1, ResultAboutSection1Dto>().ReverseMap();

            // Hakkımızda Bölüm 2
            CreateMap<AboutSection2, CreateAboutSection2Dto>().ReverseMap();
            CreateMap<AboutSection2, UpdateAboutSection2Dto>().ReverseMap();
            CreateMap<AboutSection2, GetAboutSection2ByIdDto>().ReverseMap();
            CreateMap<AboutSection2, ResultAboutSection2Dto>().ReverseMap();

            // Hakkımızda Alt Maddeleri (Bölüm 2 içindeki liste öğeleri)
            CreateMap<AboutItem2, CreateAboutItem2Dto>();
            CreateMap<AboutItem2, ResultAboutItem2Dto>();
            CreateMap<AboutItem2, UpdateAboutItem2Dto>();

            // Özellikler (Features)
            CreateMap<Feature, CreateFeatureDto>().ReverseMap();
            CreateMap<Feature, UpdateFeatureDto>().ReverseMap();
            CreateMap<Feature, GetFeatureByIdDto>().ReverseMap();
            CreateMap<Feature, ResultFeatureDto>().ReverseMap();

            // Siparişler
            CreateMap<Order, CreateOrderDto>().ReverseMap();
            CreateMap<Order, UpdateOrderDto>().ReverseMap();
            CreateMap<Order, GetOrderByIdDto>().ReverseMap();
            CreateMap<Order, ResultOrderDto>().ReverseMap();

            // Ürünler
            CreateMap<Product, CreateProductDto>().ReverseMap();
            CreateMap<Product, UpdateProductDto>().ReverseMap();
            CreateMap<Product, GetProductByIdDto>().ReverseMap();
            CreateMap<Product, ResultProductDto>().ReverseMap();

            // Yorumlar / Referanslar
            CreateMap<Testimonial, CreateTestimonialDto>().ReverseMap();
            CreateMap<Testimonial, UpdateTestimonialDto>().ReverseMap();
            CreateMap<Testimonial, GetTestimonialByIdDto>().ReverseMap();
            CreateMap<Testimonial, ResultTestimonialDto>().ReverseMap();

            // Sosyal Medya
            CreateMap<SocialMedia, CreateSocialMediaDto>().ReverseMap();
            CreateMap<SocialMedia, UpdateSocialMediaDto>().ReverseMap();
            CreateMap<SocialMedia, GetSocialMediaByIdDto>().ReverseMap();
            CreateMap<SocialMedia, ResultSocialMediaDto>().ReverseMap();

            // Sıkça Sorulan Sorular
            CreateMap<SSS, CreateSSSDto>().ReverseMap();
            CreateMap<SSS, UpdateSSSDto>().ReverseMap();
            CreateMap<SSS, GetSSSByIdDto>().ReverseMap();
            CreateMap<SSS, ResultSSSDto>().ReverseMap();

            // Hikaye Videosu
            CreateMap<StoryVideo, CreateStoryVideoDto>().ReverseMap();
            CreateMap<StoryVideo, UpdateStoryVideoDto>().ReverseMap();
            CreateMap<StoryVideo, GetStoryVideoByIdDto>().ReverseMap();
            CreateMap<StoryVideo, ResultStoryVideoDto>().ReverseMap();

            // Bülten Aboneliği
            CreateMap<Subscribe, CreateSubscribeDto>().ReverseMap();
            CreateMap<Subscribe, UpdateSubscribeDto>().ReverseMap();
            CreateMap<Subscribe, GetSubscribeByIdDto>().ReverseMap();
            CreateMap<Subscribe, ResultSubscribeDto>().ReverseMap();
        }
    }
}
