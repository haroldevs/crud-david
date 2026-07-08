using Application.GetAllEmpleado;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Register application services here
            services.AddScoped<IGetAllEmpleado, GetAllEmpleadoService>();
            return services;
        }
    }
}
