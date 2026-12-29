using DeviceMonitor.Application.Devices;
using DeviceMonitor.Domain.Entities;
using DeviceMonitor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DeviceMonitor.Infrastructure.Devices;

public class EfDeviceRepository : IDeviceRepository
{
    private readonly AppDbContext _context;

    public EfDeviceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Device>> GetAllAsync(bool? online)
    {
        var query = _context.Devices.AsQueryable();

        if (online is not null)
        {
            query = query.Where(d => d.IsOnline == online);
        }
        return await query.ToListAsync();
    }

    public async Task<Device?> GetByIdAsync(int id)
    {
        return await _context.Devices.FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<Device> AddAsync(Device device)
    {
        _context.Devices.Add(device);
        await _context.SaveChangesAsync();
        return device;
    }

    public async Task<bool> SerialNumberExistsAsync(string serialNumber)
    {
        return await _context.Devices.AnyAsync(d => d.SerialNumber == serialNumber);
    }
}