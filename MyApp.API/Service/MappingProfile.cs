
using AutoMapper;
using MyApp.API.DTOs;
using MyApp.DATA.Entities;

namespace MyApp.API.Service
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // =====================================
            // USER
            // =====================================
            CreateMap<User, UserDto>()
                .ReverseMap();

            CreateMap<CreateUserDto, User>();

            CreateMap<UpdateUserDto, User>();

            // =====================================
            // CATEGORY
            // =====================================
            CreateMap<Category, CategoryDto>()
                .ReverseMap();

            CreateMap<CreateCategoryDto, Category>();

            CreateMap<UpdateCategoryDto, Category>();

            // =====================================
            // MENU ITEM
            // =====================================
            CreateMap<MenuItem, MenuItemDto>()
                .ForMember(
                    dest => dest.CategoryName,
                    opt => opt.MapFrom(
                        src => src.Category.Name));

            CreateMap<CreateMenuItemDto, MenuItem>();

            CreateMap<UpdateMenuItemDto, MenuItem>();

            // =====================================
            // ORDER ITEM
            // =====================================
            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(
                    dest => dest.ItemName,
                    opt => opt.MapFrom(
                        src => src.MenuItem.Name));

            // =====================================
            // ORDER
            // =====================================
            // ORDER
            // =====================================
            CreateMap<Order, OrderDto>()
                .ForMember(
                    dest => dest.CustomerName,
                    opt => opt.MapFrom(
                        src => src.User.FullName))

                .ForMember(
                    dest => dest.OrderType,
                    opt => opt.MapFrom(
                        src => src.OrderType))

                // 🔥 IMPORTANT FIX
                .ForMember(
                    dest => dest.Items,
                    opt => opt.MapFrom(
                        src => src.OrderItems));
        }
    }
}
