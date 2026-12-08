using CustomAccessibility.Attributes;
using Microsoft.EntityFrameworkCore;
using BookingProApi.Core.Application.DTOs;
using BookingProApi.Core.Application.Interfaces;
using BookingProApi.Core.Domain;

namespace BookingProApi.Infrastructure.Persistence.Repositories;

[OnlyAccessibleBy("BookingProApi.Extensions.ServiceCollectionExtensions")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.AvailabilityServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.BookingServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.AdminServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.HoldPolicyServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.MediaServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.RestaurantManagementServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.WalkInTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Controllers.AdminControllerRestoreTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Controllers.AdminControllerSectionsReorderTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Controllers.AdminControllerUpdateTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Controllers.AdminControllerEmailTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Controllers.AdminControllerLookupTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Integration.RepositoryTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.RestaurantBookingAlertServiceTests")]
[ExternalAccessAllowed]
internal class RestaurantRepository(AppDbContext db) : IRestaurantRepository
{
    private readonly AppDbContext _db = db;

    public async Task<Restaurant?> GetByIdAsync(int id)
    {
        return await _db.Restaurants
            .Include(r => r.Sections)
            .ThenInclude(s => s.Tables)
            .Include(r => r.Groups)
                .ThenInclude(g => g.Members)
                    .ThenInclude(m => m.Table)
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsArchived);
    }

    // ── Bundle 2 additions ─────────────────────────────────────────────────────

    public async Task<Restaurant?> FindByIdAsync(int id)
    {
        return await _db.Restaurants.FindAsync(id);
    }

    public async Task<List<Restaurant>> GetAllActiveAsync()
    {
        return await _db.Restaurants.Where(r => !r.IsArchived).ToListAsync();
    }

    public async Task<List<Restaurant>> GetAllActiveWithSectionsAsync()
    {
        return await _db.Restaurants
            .Where(r => !r.IsArchived)
            .Include(r => r.Sections)
                .ThenInclude(s => s.Tables)
            .Include(r => r.Groups)
                .ThenInclude(g => g.Members)
                    .ThenInclude(m => m.Table)
            .ToListAsync();
    }

    public async Task<Restaurant> AddAsync(Restaurant restaurant)
    {
        _db.Restaurants.Add(restaurant);
        await _db.SaveChangesAsync();
        return restaurant;
    }

    public void Remove(Restaurant restaurant)
    {
        _db.Restaurants.Remove(restaurant);
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _db.Restaurants.AnyAsync(r => r.Id == id);
    }

    public async Task<List<LookupDto>> GetAllWithActiveBookingsCountAsync(DateTime nowUtc)
    {
        return await _db.Restaurants
            .OrderBy(r => r.Name)
            .Select(r => new LookupDto
            {
                Id = r.Id,
                Name = r.Name,
                BookingsPausedUntil = r.BookingsPausedUntil,
                IsArchived = r.IsArchived,
                ActiveBookingsCount = _db.Bookings.Count(b =>
                    b.RestaurantId == r.Id &&
                    !b.IsCancelled &&
                    b.Date <= nowUtc &&
                    (b.EndTime.HasValue ? b.EndTime.Value > nowUtc : b.Date.AddMinutes(r.DefaultBookingDurationMinutes) > nowUtc)),
                UpcomingBookingsCount = _db.Bookings.Count(b =>
                    b.RestaurantId == r.Id && !b.IsCancelled && b.Date > nowUtc)
            })
            .ToListAsync();
    }

    public async Task<RestaurantDeletePreviewDto?> GetDeletePreviewAsync(int id, DateTime nowUtc)
    {
        return await _db.Restaurants
            .Where(r => r.Id == id)
            .Select(r => new RestaurantDeletePreviewDto
            {
                Id = r.Id,
                Name = r.Name,
                IsArchived = r.IsArchived,
                SectionCount = _db.Sections.Count(s => s.RestaurantId == r.Id),
                TableCount = _db.Tables.Count(t => t.Section!.RestaurantId == r.Id),
                TableGroupCount = _db.TableGroups.Count(g => g.RestaurantId == r.Id),
                BookingCount = _db.Bookings.Count(b => b.RestaurantId == r.Id),
                UpcomingBookingCount = _db.Bookings.Count(b =>
                    b.RestaurantId == r.Id && !b.IsCancelled && b.Date > nowUtc)
            })
            .FirstOrDefaultAsync();
    }
}
