using DeviceMonitor.Application.Sites;
using DeviceMonitor.Domain.Entities;
using DeviceMonitor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DeviceMonitor.Infrastructure.Sites;

public class EfSiteRepository : ISiteRepository
{
    private readonly AppDbContext _context;

    public EfSiteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Site>> GetAllAsync(string? city)
    {
        var query = _context.Sites.AsQueryable();

        if (city is not null)
        {
            query = query.Where(s => s.City == city);
        }
        
        return await query.ToListAsync();
    }

    public async Task<Site?> GetByIdAsync(int id)
    {
        return await _context.Sites.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Site> AddAsync(Site site)
    {
        _context.Sites.Add(site);
        await _context.SaveChangesAsync();
        return site;
    }

    public async Task<bool> NameInSameCityExistsAsync(string name, string city)
    {
        return await _context.Sites.AnyAsync(s => s.Name == name && s.City == city);
    }

    public async Task<string?> GetLastCodeAsync(string prefix)
    {
        return await _context.Sites
            .Where(s => s.Code.StartsWith(prefix))
            .OrderByDescending(s => s.Code)
            .Select(s => s.Code)
            .FirstOrDefaultAsync();
    }
}