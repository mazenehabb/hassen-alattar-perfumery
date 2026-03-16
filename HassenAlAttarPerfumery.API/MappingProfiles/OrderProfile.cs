using AutoMapper;
using HassenAlAttarPerfumery.Core.Entities;
using HassenAlAttarPerfumery.Shared.OrderDtos;

namespace HassenAlAttarPerfumery.API.MappingProfiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            // Order → OrderDto
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.OrderDate,
                    opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.CustomerName,
                    opt => opt.MapFrom(src =>
                        src.User != null ? $"{src.User.FirstName} {src.User.LastName}" : string.Empty))
                .ForMember(dest => dest.CustomerEmail,
                    opt => opt.MapFrom(src => src.User != null ? src.User.Email : string.Empty))
                .ForMember(dest => dest.ShippingAddress,
                    opt => opt.MapFrom(src => src.ShippingAddress))
                .ForMember(dest => dest.OrderItems,
                    opt => opt.MapFrom(src => src.OrderItems));

            // Address → AddressDto
            CreateMap<Address, AddressDto>();

            // CreateAddressDto → Address
            CreateMap<CreateAddressDto, Address>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore());

            // UpdateAddressDto → Address
            CreateMap<UpdateAddressDto, Address>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore());
            
            // OrderItem → OrderItemDto
            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.ProductId,
                    opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src =>
                        src.Product != null ? src.Product.Name : src.ProductName))
                .ForMember(dest => dest.UnitPrice,
                    opt => opt.MapFrom(src => src.UnitPrice))
                .ForMember(dest => dest.Quantity,
                    opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.TotalPrice,
                    opt => opt.MapFrom(src => src.TotalPrice))
                .ForMember(dest => dest.ProductImage,
                    opt => opt.MapFrom(src => GetProductImageUrl(src)));

            // CreateOrderDto → Order (للتأكد من البيانات)
            CreateMap<CreateOrderDto, Order>()
                .ForMember(dest => dest.OrderItems, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.OrderNumber, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.TotalAmount, opt => opt.Ignore());
        }

        private string? GetProductImageUrl(OrderItem orderItem)
        {
            try
            {
                if (orderItem.Product?.Images == null || !orderItem.Product.Images.Any())
                    return null;

                var mainImage = orderItem.Product.Images.FirstOrDefault(i => i.IsMain);
                return mainImage?.ImageUrl ?? orderItem.Product.Images.FirstOrDefault()?.ImageUrl;
            }
            catch
            {
                return null;
            }
        }
    }
}