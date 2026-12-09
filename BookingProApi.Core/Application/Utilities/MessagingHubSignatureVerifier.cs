using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace BookingProApi.Core.Application.Utilities;

/// <summary>
/// Validates MessagingHub webhook deliveries (X-Webhook-Signature: t=&lt;unix&gt;,v1=&lt;hex&gt;).
/// Contract per API docs: HMAC-SHA256 over "&lt;t&gt;.&lt;rawBody&gt;", constant-time compare,
/// reject skews beyond the tolerance window. Raw body bytes, never a re-serialization.
/// </summary>
public static class MessagingHubSignatureVerifier
{
    public const int DefaultToleranceSeconds = 300;

    public static bool Verify(string rawBody, string? signatureHeader, string secret,
        long? nowUnix = null, int toleranceSeconds = DefaultToleranceSeconds)
    {
        if (string.IsNullOrWhiteSpace(rawBody) || string.IsNullOrWhiteSpace(secret)
            || string.IsNullOrWhiteSpace(signatureHeader))
        {
            return false;
        }

        Match match = Regex.Match(signatureHeader, @"^t=(\d+),v1=([a-f0-9]{64})$", RegexOptions.IgnoreCase);
        if (!match.Success)
        {
            return false;
        }

        long stamp = long.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        long now = nowUnix ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (Math.Abs(now - stamp) > toleranceSeconds)
        {
            return false;
        }

        using HMACSHA256 hmac = new(Encoding.UTF8.GetBytes(secret));
        byte[] expected = hmac.ComputeHash(Encoding.UTF8.GetBytes($"{stamp}.{rawBody}"));
        byte[] provided = Convert.FromHexString(match.Groups[2].Value);
        return CryptographicOperations.FixedTimeEquals(expected, provided);
    }
}
