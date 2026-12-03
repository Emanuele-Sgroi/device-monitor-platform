using DeviceMonitor.Domain.Entities;

namespace DeviceMonitor.Application.Sites;

public class SiteService
{
    private readonly ISiteRepository _repository;

    public SiteService(ISiteRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<SiteResponse>> GetAllAsync(string? city)
    {
        var sites = await _repository.GetAllAsync(city);
        return sites.Select(SiteResponse.FromEntity).ToList();
    }

    public async Task<SiteResponse?> GetByIdAsync(int id)
    {
        var site = await _repository.GetByIdAsync(id);
        return site is null ? null : SiteResponse.FromEntity(site);
    }

    public async Task<SiteResponse> CreateAsync(CreateSiteRequest request)
    {
        var site = new Site
        {
            Name = request.Name,
            Code = request.Code,
            City = request.City,
            Address = request.Address,
            IsActive = true
        };

        var created = await _repository.AddAsync(site);
        return SiteResponse.FromEntity(created);
    }
}