using DataAccess.Context;
using DataAccess.Repositories;
using Domain.Models.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccess.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<NorthwindContext>(opt =>
                opt.UseSqlServer(config.GetConnectionString("Northwind")));

            services.AddScoped<ICustomer, CustomerRepository>();

            return services;
        }
    }
}