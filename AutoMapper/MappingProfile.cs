using AutoMapper;
using OAuth2Demo.Dtos;
using OAuth2Demo.Infrastructure.Data;
using OAuth2Demo.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OAuth2Demo.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Domain -> Response
            CreateMap<Product, ProductResponseDto>();

            // Request -> Domain
            CreateMap<ProductRequestDto, Product>();

            // Domain <-> DB Entity
            CreateMap<Product, TblProduct>().ReverseMap();
        }
    }
}
