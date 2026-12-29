using DeviceMonitor.Application.Common;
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

    public async Task<Result<SiteResponse>> CreateAsync(CreateSiteRequest request)
    {

        if (await _repository.NameInSameCityExistsAsync(request.Name, request.City))
        {
            return Result<SiteResponse>.Failure(ErrorType.Conflict, $"Site Name {request.Name} already exists in this city: {request.City}.");
        }
        
        var site = new Site
        {
            Name = request.Name,
            Code = request.Code,
            City = request.City,
            Address = request.Address,
            IsActive = true
        };
        
        var created = await _repository.AddAsync(site);
        
        return Result<SiteResponse>.Success(SiteResponse.FromEntity(created));
    }
}