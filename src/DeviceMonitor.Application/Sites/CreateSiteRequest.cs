namespace DeviceMonitor.Application.Sites;

public record CreateSiteRequest(
    string Name,
    string Code,
    string City,
    string Address);