using CustomAccessibility.Attributes;
using Microsoft.AspNetCore.DataProtection;
using BookingProApi.Core.Application.Interfaces;

namespace BookingProApi.Infrastructure.Plugins;

[OnlyAccessibleBy("BookingProApi.Extensions.ServiceCollectionExtensions")]
[ExternalAccessAllowed]
internal sealed class PluginSecretProtector(IDataProtectionProvider provider) : IPluginSecretProtector
{
    private const string Purpose = "Plugin.WebhookSecret";
    private readonly IDataProtector _protector = provider.CreateProtector(Purpose);

    public string Encrypt(string plainText) => _protector.Protect(plainText);

    public string Decrypt(string cipherText) => _protector.Unprotect(cipherText);
}
