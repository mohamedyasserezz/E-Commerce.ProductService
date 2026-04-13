using AutoMapper;
using ProductMicroService.BLL.DTO;
using ProductMicroService.DAL.Entities;

namespace ProductMicroService.BLL.Mappers;

public class ProductAddRequestToProductMappingProfile : Profile
{
    public ProductAddRequestToProductMappingProfile()
    {
        CreateMap<ProductAddRequest, Product>()
            .ForMember(dest => dest.ProductId, opt => opt.Ignore());
    }
}
