using BookingProApi.Core.Application.Interfaces;
using BookingProApi.Core.Application.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BookingProApi.Controllers;

/// <summary>
/// Receiver for MessagingHub webhook deliveries (delivery receipts etc.). The endpoint is
/// intentionally thin: verify the HMAC signature over the raw body, log the event, answer
/// 2xx inside the 15-second budget. Heavy lifting never happens inline; replay protection
/// relies on the delivery id dedupe guidance of the sender.
/// </summary>
[ApiController]
[Route("api/mh/webhook")]
public class MessagingHubWebhookController(IOptions<MessagingHubOptions> optionsAccessor, ILogger<MessagingHubWebhookController> logger) : ControllerBase
{
    private readonly MessagingHubOptions _options = optionsAccessor.Value;

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Receive()
    {
        Request.EnableBuffering();
        using StreamReader reader = new(Request.Body, leaveOpen: true);
        string rawBody = await reader.ReadToEndAsync();

        string? signature = Request.Headers["X-Webhook-Signature"].FirstOrDefault();

        if (!string.IsNullOrWhiteSpace(_options.WebhookSecret)
            && !MessagingHubSignatureVerifier.Verify(rawBody, signature, _options.WebhookSecret))
        {
            logger.LogWarning("[MsgHub] Webhook rejected: signature mismatch");
            return Unauthorized();
        }

        string eventName = Request.Headers["X-Webhook-Event"].FirstOrDefault() ?? "unknown";
        string deliveryId = Request.Headers["X-Webhook-Delivery-Id"].FirstOrDefault() ?? "-";
        logger.LogInformation("[MsgHub] Webhook {Event} delivery {DeliveryId} accepted ({Bytes} bytes)",
            eventName, deliveryId, rawBody.Length);

        // Buffered rewind lets other middleware/options readers re-read the body if needed.
        Request.Body.Position = 0;
        return Ok();
    }
}
