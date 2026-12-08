using BookingProApi.Core.Application.Interfaces;

namespace BookingProApi.Tests.Holds;

internal sealed class FakeClock(DateTime initial) : ISystemClock
{
    public DateTime UtcNow { get; set; } = initial;

    public void Advance(TimeSpan by) => UtcNow += by;
}
