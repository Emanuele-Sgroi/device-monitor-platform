using DeviceMonitor.Domain.Enums;

namespace DeviceMonitor.Application.Devices;

public record CreateDeviceRequest(
    string Name,
    string SerialNumber,
    string Room,
    DeviceType Type,
    int SiteId
    );