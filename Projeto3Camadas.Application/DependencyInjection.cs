using Microsoft.Extensions.DependencyInjection;
using Projeto3Camadas.Application.Contracts;
using Projeto3Camadas.Application.Services;

namespace Projeto3Camadas.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IPedidoService, PedidoService>();
            return services;
        }
    }
}
