// ملف: MappingProfiles/ProductProfile.cs
using AutoMapper;
using HassenAlAttarPerfumery.Core.Entities;
using HassenAlAttarPerfumery.Shared.ProductDtos;
using HassenAlAttarPerfumery.Shared.CategoryDtos;

namespace HassenAlAttarPerfumery.API.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            // من Product لـ ProductDto
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.Images,
                    opt => opt.MapFrom(src => src.Images))
                .ForMember(dest => dest.AvailableSizes,
                    opt => opt.MapFrom(src => src.AvailableSizes));

            // من ProductImage لـ ProductImageDto
            CreateMap<ProductImage, ProductImageDto>();

            // من ProductSize لـ ProductSizeDto
            CreateMap<ProductSize, ProductSizeDto>();

            // من CreateProductDto لـ Product
            CreateMap<CreateProductDto, Product>()
                .ForMember(dest => dest.Images,
                    opt => opt.MapFrom(src => src.Images))
                .ForMember(dest => dest.AvailableSizes,
                    opt => opt.MapFrom(src => src.AvailableSizes))
                .ForMember(dest => dest.AverageRating,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Reviews,
                    opt => opt.Ignore());

            // من CreateProductImageDto لـ ProductImage
            CreateMap<CreateProductImageDto, ProductImage>();

            // من CreateProductSizeDto لـ ProductSize
            CreateMap<CreateProductSizeDto, ProductSize>();

            // من UpdateProductDto لـ Product
            CreateMap<UpdateProductDto, Product>()
                .ForMember(dest => dest.Images, opt => opt.Ignore())
                .ForMember(dest => dest.AvailableSizes, opt => opt.Ignore())
                .ForMember(dest => dest.Reviews, opt => opt.Ignore())
                .ForMember(dest => dest.AverageRating, opt => opt.Ignore());
        }
    }
}