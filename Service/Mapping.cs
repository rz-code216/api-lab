using AutoMapper;
using DTO;
using Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    //The assignment asks every service class to implement an interface: which interface does Mapping implement, or is it a service?
    public class Mapping: Profile
    {
        public Mapping()
        {
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<UserRegisterDto, User>().ReverseMap();
            CreateMap<UserLoginDto, User>().ReverseMap();
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<OrderItem, OrderItemDto>();
            CreateMap<Order, OrderDtoGet>();
            CreateMap<Order, OrderCreateDto>();
            CreateMap<Category, categoryDto>().ReverseMap();
        }
    }
}
