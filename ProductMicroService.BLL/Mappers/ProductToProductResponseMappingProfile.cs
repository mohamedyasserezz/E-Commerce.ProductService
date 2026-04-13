using AutoMapper;
using ProductMicroService.BLL.DTO;
using ProductMicroService.DAL.Entities;

namespace ProductMicroService.BLL.Mappers
{
    public class ProductToProductResponseMappingProfile : Profile
    {
        public ProductToProductResponseMappingProfile()
        {
            CreateMap<Product, ProductResponse>();
        }
    }
}
