using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductMicroService.BLL.Mappers;
using AutoMapper;
using FluentValidation;
using ProductMicroService.BLL.ServiceContracts;
using ProductMicroService.BLL.Services;
using ProductMicroService.BLL.Validators;

namespace ProductMicroService.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBLL(this IServiceCollection services, IConfiguration configuration)
    {
        // TODO: Add your BLL services here

        services.AddAutoMapper(_ => { }, typeof(ProductAddRequestToProductMappingProfile).Assembly);
        services.AddValidatorsFromAssemblyContaining<ProductAddRequestValidator>();

        services.AddScoped<IProductService, ProductService>();

        return services;
    }
}
