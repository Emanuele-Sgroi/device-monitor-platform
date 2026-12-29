using DeviceMonitor.Application.Devices;

namespace DeviceMonitor.Api.Endpoints;

public static class DeviceEndpoints
{
    public static void MapDeviceEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/devices");

        group.MapGet("/", async (bool? online, DeviceService service) =>
        {
            return await service.GetAllAsync(online);
        });

        group.MapGet("/{id:int}", async (int id, DeviceService service) =>
        {
            var device = await service.GetByIdAsync(id);
            return device is null ? Results.NotFound() : Results.Ok(device);
        });

        group.MapPost("/", async (CreateDeviceRequest request, DeviceService service) =>
        {
            var result = await service.CreateAsync(request);
            return result.Value is null
                ? result.Error!.ToProblem()
                : Results.Created($"/devices/{result.Value.Id}", result.Value);
        });
    }
}