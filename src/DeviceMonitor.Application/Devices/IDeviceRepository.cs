using DeviceMonitor.Domain.Entities;

namespace DeviceMonitor.Application.Devices;

public interface IDeviceRepository
{
    Task<IReadOnlyList<Device>> GetAllAsync(bool? online);
    Task<Device?> GetByIdAsync(int id);
    Task<Device> AddAsync(Device device);
    Task<bool> SerialNumberExistsAsync(string serialNumber);
}