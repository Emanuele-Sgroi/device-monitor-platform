using DeviceMonitor.Application.Devices;
using DeviceMonitor.Domain.Entities;

namespace DeviceMonitor.Api.Endpoints;

public static class DeviceEndpoints
{
    public static void MapDeviceEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/devices");

        group.MapGet("/", async (bool? online, IDeviceRepository repository) =>
        {
            return await repository.GetAllAsync(online);
        });

        group.MapGet("/{id:int}", async (int id, IDeviceRepository repository) =>
        {
            var device = await repository.GetByIdAsync(id);
            return device is null ? Results.NotFound() : Results.Ok(device);
        });

        group.MapPost("/", async (Device device, IDeviceRepository repository) =>
        {
            var created = await repository.AddAsync(device);
            return Results.Created($"/devices/{created.Id}", created);
        });
    }
}