using AutoMapper;
using ProductMicroService.BLL.DTO;
using ProductMicroService.DAL.Entities;

namespace ProductMicroService.BLL.Mappers;

public class ProductUpdateRequestToProductMappingProfile : Profile
{
    public ProductUpdateRequestToProductMappingProfile()
    {
        CreateMap<ProductUpdateRequest, Product>();
    }
}
