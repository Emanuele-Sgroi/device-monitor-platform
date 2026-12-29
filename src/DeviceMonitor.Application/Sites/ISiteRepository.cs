using DeviceMonitor.Domain.Entities;

namespace DeviceMonitor.Application.Sites;

public interface ISiteRepository
{
    Task<IReadOnlyList<Site>> GetAllAsync(string? city);
    Task<Site?> GetByIdAsync(int id);
    Task<Site> AddAsync(Site site);
    Task<bool> NameInSameCityExistsAsync(string name, string city);
    Task<string?> GetLastCodeAsync(string prefix);
}