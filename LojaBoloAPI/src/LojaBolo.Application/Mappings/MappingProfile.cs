using AutoMapper;
using LojaBolo.Application.DTOs;
using LojaBolo.Domain.Entities;

namespace LojaBolo.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Category
        CreateMap<Category, CategoryResponse>();

        // Product
        CreateMap<Product, ProductResponse>()
            .ForMember(dest => dest.CategoryName,
                opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty));

        // Customer
        CreateMap<Customer, CustomerResponse>();

        // Order
        CreateMap<Order, OrderResponse>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items))
            .ForMember(dest => dest.CustomerName,
                opt => opt.MapFrom(src => src.Customer != null ? src.Customer.FullName : string.Empty));

        // OrderItem
        CreateMap<OrderItem, OrderItemResponse>();
    }
}
