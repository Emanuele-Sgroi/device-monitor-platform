using DeviceMonitor.Application.Sites;

namespace DeviceMonitor.Api.Endpoints;

public static class SiteEndpoints
{
    public static void MapSiteEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/sites");
        
        group.MapGet("/", async (string? city, SiteService service) =>
        {
            return await service.GetAllAsync(city);
        });

        group.MapGet("/{id:int}", async (int id, SiteService service) =>
        {
            var site = await service.GetByIdAsync(id);
            return site is null ? Results.NotFound() : Results.Ok(site);
        });

        group.MapPost("/", async (CreateSiteRequest request, SiteService service) =>
        {
            var created = await service.CreateAsync(request);
            return Results.Created($"/sites/{created.Id}", created);
        });
    }
}