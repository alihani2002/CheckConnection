using Microsoft.Extensions.DependencyInjection;
using Ping.Application.Services;
namespace Ping.Application
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {

            services.AddScoped<IPingServices, PingServices>();
            services.AddScoped<IPingLogsServices, PingLogsServices>();

            return services;

        }
    }
}
