using Domain.IRepositories;
using Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Register infrastructure services here
            services.AddScoped<Database.DatabaseConnection>();

            services.AddScoped<IEmpleadoRepository,EmpleadoRepository>();

            return services;
        }
    }
}
