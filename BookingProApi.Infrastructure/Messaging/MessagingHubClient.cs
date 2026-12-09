using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using BookingProApi.Core.Application.Interfaces;
using BookingProApi.Core.Application.Utilities;
using Microsoft.Extensions.Options;

namespace BookingProApi.Infrastructure.Messaging;

/// <summary>
/// REST client for MessagingHub (POST /messages/sms). Transport failures surface as
/// exceptions for the caller's failure log; a disabled integration returns null and
/// never touches the network. Keys and secrets live in configuration, never here.
/// </summary>
public sealed class MessagingHubClient(HttpClient http, IOptions<MessagingHubOptions> options) : IMessagingHubClient
{
    private readonly MessagingHubOptions _options = options.Value;

    public async Task<long?> SendSmsAsync(string to, string body, string? reference = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled || string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            return null;
        }

        HttpRequestMessage request = new(HttpMethod.Post, $"{_options.BaseUrl.TrimEnd('/')}/messages/sms");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        if (!string.IsNullOrEmpty(idempotencyKey))
        {
            request.Headers.Add("Idempotency-Key", idempotencyKey);
        }

        Dictionary<string, string?> payload = new()
        {
            ["to"] = to,
            ["body"] = body,
        };
        if (!string.IsNullOrEmpty(reference))
        {
            payload["reference"] = reference;
        }
        request.Content = JsonContent.Create(payload);

        using HttpResponseMessage response = await http.SendAsync(request, cancellationToken).ConfigureAwait(false);

        // 202 is the documented acceptance code; some proxies collapse it, tolerate 200 too.
        if ((int)response.StatusCode is not (200 or 202))
        {
            string detail = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            throw new HttpRequestException(
                $"MessagingHub send failed: HTTP {(int)response.StatusCode} {Truncate(detail, 400)}");
        }

        using JsonDocument doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false));
        return doc.RootElement.TryGetProperty("data", out JsonElement data)
            && data.TryGetProperty("id", out JsonElement id)
            && id.ValueKind == JsonValueKind.Number
            && id.TryGetInt64(out long messageId)
            ? messageId
            : null;
    }

    private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];
}
