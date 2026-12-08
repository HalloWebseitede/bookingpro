using CustomAccessibility.Attributes;
using Microsoft.EntityFrameworkCore;
using BookingProApi.Core.Application.Interfaces;
using BookingProApi.Core.Domain;

namespace BookingProApi.Infrastructure.Persistence.Repositories;

[OnlyAccessibleBy("BookingProApi.Extensions.ServiceCollectionExtensions")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.BrandServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.MediaServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.BookingServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.BookingConfirmationServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.NativeAppStatusServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.WalletPassServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.GuestReminderServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.WaitlistReadyNotifierTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.RestaurantBookingAlertServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.EmbedSettingsServiceTests")]
[ExternalAccessAllowed]
internal class BrandSettingsRepository(AppDbContext db) : IBrandSettingsRepository
{
    private readonly AppDbContext _db = db;

    public async Task<BrandSettings?> GetAsync()
    {
        return await _db.Set<BrandSettings>().FirstOrDefaultAsync();
    }

    public async Task<BrandSettings> AddAsync(BrandSettings brand)
    {
        _db.Set<BrandSettings>().Add(brand);
        await _db.SaveChangesAsync();
        return brand;
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}
