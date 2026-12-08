using CustomAccessibility.Attributes;
using Microsoft.EntityFrameworkCore;
using BookingProApi.Core.Application.Interfaces;
using BookingProApi.Core.Domain;

namespace BookingProApi.Infrastructure.Persistence.Repositories;

[OnlyAccessibleBy("BookingProApi.Extensions.ServiceCollectionExtensions")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.BookingServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.AdminServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.NotificationServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.BookingNotificationServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.RestaurantManagementServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.WalkInTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Controllers.AdminControllerRestoreTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Controllers.AdminControllerSectionsReorderTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Controllers.AdminControllerUpdateTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Controllers.AdminControllerEmailTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Controllers.AdminControllerLookupTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Integration.RepositoryTests")]
[ExternalAccessAllowed]
internal class TableRepository(AppDbContext db) : ITableRepository
{
    private readonly AppDbContext _db = db;

    public async Task<Table?> GetByIdAsync(int id)
    {
        return await _db.Tables.FindAsync(id);
    }

    // ── Bundle 2 additions ─────────────────────────────────────────────────────

    public async Task<Table?> FindByIdAsync(int id)
    {
        return await _db.Tables.FindAsync(id);
    }

    public async Task<Table?> GetWithSectionRestaurantAsync(int tableId, int sectionId)
    {
        return await _db.Tables
            .Include(t => t.Section)
                .ThenInclude(s => s!.Restaurant)
            .FirstOrDefaultAsync(t => t.Id == tableId && t.SectionId == sectionId);
    }

    public async Task<Table?> GetWithSectionForRestaurantAsync(int tableId, int restaurantId)
    {
        return await _db.Tables
            .Include(t => t.Section)
            .FirstOrDefaultAsync(t => t.Id == tableId && t.Section!.RestaurantId == restaurantId);
    }

    public async Task<int> CountByRestaurantAsync(int restaurantId)
    {
        return await _db.Tables.CountAsync(t => t.Section!.RestaurantId == restaurantId);
    }

    public async Task AddAsync(Table table)
    {
        _db.Tables.Add(table);
        await _db.SaveChangesAsync();
    }

    public void Remove(Table table)
    {
        _db.Tables.Remove(table);
    }

    public async Task<Table?> GetForRestaurantAsync(int tableId, int sectionId, int restaurantId)
    {
        return await _db.Tables
            .Include(t => t.Section)
            .FirstOrDefaultAsync(t => t.Id == tableId && t.SectionId == sectionId && t.Section!.RestaurantId == restaurantId);
    }

    public async Task<List<Table>> GetManyForRestaurantAsync(IReadOnlyList<int> tableIds, int restaurantId)
    {
        return await _db.Tables
            .Include(t => t.Section)
            .Where(t => tableIds.Contains(t.Id) && t.Section!.RestaurantId == restaurantId)
            .ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}
