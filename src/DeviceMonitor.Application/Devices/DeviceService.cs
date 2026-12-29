using DeviceMonitor.Application.Common;
using DeviceMonitor.Application.Sites;
using DeviceMonitor.Domain.Entities;

namespace DeviceMonitor.Application.Devices;

public class DeviceService
{
    private readonly IDeviceRepository _repository;
    private readonly ISiteRepository _siteRepository;

    public DeviceService(IDeviceRepository repository, ISiteRepository siteRepository)
    {
        _repository = repository;
        _siteRepository = siteRepository;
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

    public async Task<Result<DeviceResponse>> CreateAsync(CreateDeviceRequest request)
    {
        
        var site = await _siteRepository.GetByIdAsync(request.SiteId);

        if (site is null)
        {
            return Result<DeviceResponse>.Failure(ErrorType.Invalid, $"Site {request.SiteId} does not exist.");
        }

        if (!site.IsActive)
        {
            return Result<DeviceResponse>.Failure(ErrorType.Conflict, $"Site {request.SiteId} is not active.");
        }

        if (await _repository.SerialNumberExistsAsync(request.SerialNumber))
        {
            return Result<DeviceResponse>.Failure(ErrorType.Conflict, $"Serial number {request.SerialNumber} already exists.");
        }
        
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
        return Result<DeviceResponse>.Success(DeviceResponse.FromEntity(created));
    }
}