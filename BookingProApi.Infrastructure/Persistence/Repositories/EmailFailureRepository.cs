using CustomAccessibility.Attributes;
using Microsoft.EntityFrameworkCore;
using BookingProApi.Core.Application.Interfaces;
using BookingProApi.Core.Domain;

namespace BookingProApi.Infrastructure.Persistence.Repositories;

[OnlyAccessibleBy("BookingProApi.Extensions.ServiceCollectionExtensions")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.BookingServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.BookingConfirmationServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.EmailSettingsServiceTests")]
[OnlyAccessibleBy("BookingProApi.Tests.Services.RestaurantBookingAlertServiceTests")]
[ExternalAccessAllowed]
internal class EmailFailureRepository(AppDbContext db) : IEmailFailureRepository
{
    private readonly AppDbContext _db = db;

    public async Task AddAsync(EmailFailure failure)
    {
        _db.EmailFailures.Add(failure);
        await _db.SaveChangesAsync();
    }

    public async Task<List<EmailFailure>> GetRecentAsync(int count = 50)
    {
        return await _db.EmailFailures
            .OrderByDescending(f => f.AttemptedAt)
            .Take(count)
            .ToListAsync();
    }
}
