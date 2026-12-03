using DeviceMonitor.Domain.Entities;

namespace DeviceMonitor.Application.Sites;

public record SiteResponse(
    int Id,
    string Name,
    string Code,
    string City,
    string Address,
    bool IsActive)
{
    public static SiteResponse FromEntity(Site site) =>
        new(site.Id, site.Name, site.Code, site.City, site.Address, site.IsActive);
}