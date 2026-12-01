using DeviceMonitor.Application.Devices;
using DeviceMonitor.Application.Sites;
using DeviceMonitor.Infrastructure.Devices;
using DeviceMonitor.Infrastructure.Persistence;
using DeviceMonitor.Infrastructure.Sites;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DeviceMonitor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Postgres"))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IDeviceRepository, EfDeviceRepository>();
        services.AddScoped<ISiteRepository, EfSiteRepository>();

        return services;
    }
}