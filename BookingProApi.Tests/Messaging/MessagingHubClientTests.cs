using System.Net;
using System.Text;
using System.Text.Json;
using BookingProApi.Core.Application.Interfaces;
using BookingProApi.Infrastructure.Messaging;
using Microsoft.Extensions.Options;

namespace BookingProApi.Tests.Messaging;

public class MessagingHubClientTests
{
    private sealed class RecordingHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        public HttpRequestMessage? LastRequest { get; private set; }
        public string? LastBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            if (request.Content != null)
            {
                LastBody = await request.Content.ReadAsStringAsync(cancellationToken);
            }
            return responder(request);
        }
    }

    private static MessagingHubOptions Options(bool enabled = true, string apiKey = "test-key") => new()
    {
        Enabled = enabled,
        ApiKey = apiKey,
        BaseUrl = "https://mh.example/api/v1",
    };

    [Fact]
    public async Task SendAsync_PostsToSmsEndpoint_WithBearerAndIdempotency()
    {
        RecordingHandler handler = new(_ => new(HttpStatusCode.Accepted)
        {
            Content = new StringContent("{\"data\":{\"id\":902,\"status\":\"queued\"}}", Encoding.UTF8, "application/json"),
        });
        HttpClient http = new(handler) { BaseAddress = new Uri("https://mh.example/") };
        MessagingHubClient client = new(http, Microsoft.Extensions.Options.Options.Create(Options()));

        long? id = await client.SendSmsAsync("+491701234567", "Test", "ref-1", "idem-42");

        Assert.Equal(902, id);
        Assert.NotNull(handler.LastRequest);
        Assert.EndsWith("/messages/sms", handler.LastRequest!.RequestUri!.ToString());
        Assert.Equal("Bearer test-key", handler.LastRequest.Headers.Authorization!.ToString());
        Assert.Equal("idem-42", handler.LastRequest.Headers.GetValues("Idempotency-Key").First());

        using JsonDocument body = JsonDocument.Parse(handler.LastBody!);
        Assert.Equal("+491701234567", body.RootElement.GetProperty("to").GetString());
        Assert.Equal("Test", body.RootElement.GetProperty("body").GetString());
        Assert.Equal("ref-1", body.RootElement.GetProperty("reference").GetString());
    }

    [Fact]
    public async Task SendAsync_ReturnsNull_WhenDisabled()
    {
        RecordingHandler handler = new(_ => new(HttpStatusCode.Accepted) { Content = new StringContent("{}") });
        MessagingHubClient client = new(new HttpClient(handler),
            Microsoft.Extensions.Options.Options.Create(Options(enabled: false)));

        long? id = await client.SendSmsAsync("+491701234567", "Test");

        Assert.Null(id);
        Assert.Null(handler.LastRequest);
    }

    [Fact]
    public async Task SendAsync_Throws_OnDefinitiveError_AndCarriesDetail()
    {
        RecordingHandler handler = new(_ => new(HttpStatusCode.UnprocessableEntity)
        {
            Content = new StringContent("{\"error\":{\"code\":\"validation_failed\"}}", Encoding.UTF8, "application/json"),
        });
        MessagingHubClient client = new(new HttpClient(handler), Microsoft.Extensions.Options.Options.Create(Options()));

        HttpRequestException ex = await Assert.ThrowsAsync<HttpRequestException>(
            () => client.SendSmsAsync("nope", "x"));

        Assert.Contains("422", ex.Message);
        Assert.Contains("validation_failed", ex.Message);
    }
}
