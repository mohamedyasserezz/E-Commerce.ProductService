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

            var connectionString = configuration.GetConnectionString("DefaultConnection")!;

            connectionString = connectionString
                .Replace("$MYSQL_HOST", Environment.GetEnvironmentVariable("MYSQL_HOST"))
                .Replace("$MYSQL_PASSWORD", Environment.GetEnvironmentVariable("MYSQL_PASSWORD"))
                .Replace("$MYSQL_USER", Environment.GetEnvironmentVariable("MYSQL_USER"))
                .Replace("$MYSQL_DATABASE", Environment.GetEnvironmentVariable("MYSQL_DATABASE"))
                .Replace("$MYSQL_PORT", Environment.GetEnvironmentVariable("MYSQL_PORT"));


            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseMySQL(connectionString);
            });


            services.AddScoped<IProductRepostory, ProductRepostory>();

            return services;
        }
    }
}
