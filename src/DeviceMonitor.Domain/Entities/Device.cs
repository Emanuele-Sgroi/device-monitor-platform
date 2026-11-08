using DeviceMonitor.Domain.Enums;

namespace DeviceMonitor.Domain.Entities;

public class Device
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Room { get; set; } = string.Empty;
    public bool IsOnline { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public DeviceType Type { get; set; }
    public int SiteId { get; set; }
    public Site Site { get; set; } = null!;
}