using DeviceMonitor.Domain.Entities;

namespace DeviceMonitor.Application.Devices;

public class DeviceService
{
    private readonly IDeviceRepository _repository;

    public DeviceService(IDeviceRepository repository)
    {
        _repository = repository;
    }
    
    public async Task<IReadOnlyList<DeviceResponse>> GetAllAsync(bool? online)
    {
        var devices = await _repository.GetAllAsync(online);
        return devices.Select(DeviceResponse.FromEntity).ToList();
    }

    public async Task<DeviceResponse?> GetByIdAsync(int id)
    {
        var device = await _repository.GetByIdAsync(id);
        return device is null ? null : DeviceResponse.FromEntity(device);
    }

    public async Task<DeviceResponse> CreateAsync(CreateDeviceRequest request)
    {
        var device = new Device
        {
            Name = request.Name,
            SerialNumber = request.SerialNumber,
            Room = request.Room,
            Type = request.Type,
            SiteId = request.SiteId,
            IsOnline = false
        };

        var created = await _repository.AddAsync(device);
        return DeviceResponse.FromEntity(created);
    }
}