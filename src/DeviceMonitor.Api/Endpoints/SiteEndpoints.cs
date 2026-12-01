using DeviceMonitor.Application.Sites;
using DeviceMonitor.Domain.Entities;

namespace DeviceMonitor.Api.Endpoints;

public static class SiteEndpoints
{
    public static void MapSiteEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/sites");
        
        group.MapGet("/", async (string? city, ISiteRepository repository) =>
        {
            return await repository.GetAllAsync(city);
        });

        group.MapGet("/{id:int}", async (int id, ISiteRepository repository) =>
        {
            var site = await repository.GetByIdAsync(id);
            return site is null ? Results.NotFound() : Results.Ok(site);
        });

        group.MapPost("/", async (Site site, ISiteRepository repository) =>
        {
            var created = await repository.AddAsync(site);
            return Results.Created($"/sites/{created.Id}", created);
        });
    }
}