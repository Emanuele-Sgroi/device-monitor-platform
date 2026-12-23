using DeviceMonitor.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace DeviceMonitor.Application.Devices;

public record CreateDeviceRequest(
   [Required, MaxLength(100)] string Name,
   [Required, MaxLength(50)] string SerialNumber,
   [Required, MaxLength(100)] string Room,
   [EnumDataType(typeof(DeviceType))] DeviceType Type,
   [Range(1, int.MaxValue)] int SiteId
    );