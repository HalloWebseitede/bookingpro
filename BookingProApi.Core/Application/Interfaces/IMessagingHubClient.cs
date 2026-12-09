using BookingProApi.Core.Application.Utilities;

namespace BookingProApi.Core.Application.Interfaces;

/// <summary>
/// Thin client contract for the MessagingHub REST API (https://www.messaginghub.de/api/v1).
/// A sender-side integration: guest- and staff-facing notifications travel the same
/// workspace as the operator's other messaging. Disabled/unsigned configurations
/// short-circuit to <c>null</c> so booking flows never depend on connectivity.
/// </summary>
public interface IMessagingHubClient
{
    /// <summary>
    /// Queues a text SMS. Returns the MessagingHub message id on 202 Accepted,
    /// <c>null</c> when the integration is disabled, and throws for transport/4xx errors
    /// the caller should log (the API is idempotent via the key below).
    /// </summary>
    Task<long?> SendSmsAsync(string to, string body, string? reference = null, string? idempotencyKey = null, CancellationToken cancellationToken = default);
}

/// <summary>Bind from configuration ("MessagingHub" section). Plain POCO so Core never references Options abstractions.</summary>
public sealed class MessagingHubOptions
{
    public const string SectionName = "MessagingHub";

    /// <summary>Master switch. When false every client call is a cheap no-op.</summary>
    public bool Enabled { get; set; }

    /// <summary>Workspace API key carrying sms.send. Stored outside source control.</summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>API root; overridable so staging workspaces can be targeted.</summary>
    public string BaseUrl { get; set; } = "https://www.messaginghub.de/api/v1";

    /// <summary>Shared secret returned when the webhook endpoint was registered; empty disables verification.</summary>
    public string WebhookSecret { get; set; } = string.Empty;
}
