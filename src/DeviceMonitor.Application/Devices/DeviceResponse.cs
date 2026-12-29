using DeviceMonitor.Domain.Entities;
using DeviceMonitor.Domain.Enums;

namespace DeviceMonitor.Application.Devices;

public record DeviceResponse(
    int Id,
    string Name,
    string SerialNumber,
    string Room,
    DeviceType Type,
    bool IsOnline,
    int SiteId)
{
    public static DeviceResponse FromEntity(Device device) =>
        new(device.Id, device.Name, device.SerialNumber, device.Room,
            device.Type, device.IsOnline, device.SiteId);
}