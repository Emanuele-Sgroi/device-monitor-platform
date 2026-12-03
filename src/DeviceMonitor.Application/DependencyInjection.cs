using DeviceMonitor.Application.Devices;
using DeviceMonitor.Application.Sites;
using Microsoft.Extensions.DependencyInjection;

namespace DeviceMonitor.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<DeviceService>();
        services.AddScoped<SiteService>();

        return services;
    }
}