using System.Security.Cryptography;
using System.Text;
using BookingProApi.Core.Application.Utilities;

namespace BookingProApi.Tests.Messaging;

public class MessagingHubSignatureVerifierTests
{
    private const long FixedNow = 1_800_000_000;

    private static (string Secret, string Header, string Body) Signed(long timestamp, string body, string secret = "whsec")
    {
        using HMACSHA256 hmac = new(Encoding.UTF8.GetBytes(secret));
        string hex = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes($"{timestamp}.{body}"))).ToLowerInvariant();
        return (secret, $"t={timestamp},v1={hex}", body);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(299)]
    public void Verify_AcceptsFreshSignatures(int skewSeconds)
    {
        (_, string header, string body) = Signed(FixedNow - skewSeconds, "{\"event\":\"sms.delivered\"}");
        Assert.True(MessagingHubSignatureVerifier.Verify(body, header, "whsec", FixedNow));
    }

    [Fact]
    public void Verify_RejectsExpiredSignatures()
    {
        (_, string header, string body) = Signed(FixedNow - 301, "{\"event\":\"sms.delivered\"}");
        Assert.False(MessagingHubSignatureVerifier.Verify(body, header, "whsec", FixedNow));
    }

    [Fact]
    public void Verify_RejectsTamperedBody()
    {
        (_, string header, string _) = Signed(FixedNow, "{\"event\":\"sms.delivered\"}");
        Assert.False(MessagingHubSignatureVerifier.Verify(
            "{\"event\":\"sms.failed\"}", header, "whsec", FixedNow));
    }

    [Theory]
    [InlineData("")]
    [InlineData("t=abc,v1=zz")]
    [InlineData("signature")]
    public void Verify_RejectsMalformedHeaders(string header)
    {
        Assert.False(MessagingHubSignatureVerifier.Verify("{}", header, "whsec", FixedNow));
    }
}
