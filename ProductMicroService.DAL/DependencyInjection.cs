using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductMicroService.DAL.Data;
using ProductMicroService.DAL.Repositories;
using ProductMicroService.DAL.RepositoriesContract;

namespace ProductMicroService.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDAL(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseMySQL(configuration.GetConnectionString("DefaultConnection")!);
            });


            services.AddScoped<IProductRepostory, ProductRepostory>();

            return services;
        }
    }
}
