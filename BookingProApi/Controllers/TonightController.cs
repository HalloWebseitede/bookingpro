using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BookingProApi.Core.Application.Services;
using BookingProApi.Core.Application.Utilities;
using BookingProApi.Infrastructure.Auth;

namespace BookingProApi.Controllers;

[ApiController]
[Authorize(Policy = AuthPolicies.RequireAdmin)]
public class TonightController(TonightService tonightService) : ControllerBase
{
    private readonly TonightService _tonight = tonightService;

    [HttpGet("api/admin/restaurants/{restaurantId:int}/tonight")]
    [RequiresScope(ApiKeyScopes.Bookings, ApiKeyScopes.Read)]
    public async Task<IActionResult> Get(int restaurantId)
        => Ok(await _tonight.GetAsync(restaurantId));
}
