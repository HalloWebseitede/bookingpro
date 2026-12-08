using CustomAccessibility.Attributes;
using Microsoft.EntityFrameworkCore;
using BookingProApi.Core.Application.Interfaces;
using BookingProApi.Core.Domain;

namespace BookingProApi.Infrastructure.Persistence.Repositories;

[OnlyAccessibleBy("BookingProApi.Extensions.ServiceCollectionExtensions")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.SocialLinkServiceTests")]
[ExternalAccessAllowed]
internal class SocialLinkRepository(AppDbContext db) : ISocialLinkRepository
{
    private readonly AppDbContext _db = db;

    public async Task<List<SocialLink>> GetAllAsync()
    {
        return await _db.SocialLinks
            .OrderBy(s => s.SortOrder)
            .ThenBy(s => s.Id)
            .ToListAsync();
    }

    public async Task<SocialLink?> FindByIdAsync(int id)
    {
        return await _db.SocialLinks.FindAsync(id);
    }

    public async Task<SocialLink> AddAsync(SocialLink link)
    {
        _db.SocialLinks.Add(link);
        await _db.SaveChangesAsync();
        return link;
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }

    public void Remove(SocialLink link)
    {
        _db.SocialLinks.Remove(link);
    }
}
