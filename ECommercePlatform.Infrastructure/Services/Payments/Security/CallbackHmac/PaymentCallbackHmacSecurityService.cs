using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using ECommercePlatform.Core.Contracts.Providers.Payment;
using ECommercePlatform.Infrastructure.Abstractions.Payments;
using Microsoft.Extensions.Options;

namespace ECommercePlatform.Infrastructure.Services.Payments.Security.CallbackHmac;

public sealed class PaymentCallbackHmacSecurityService : IPaymentCallbackHmacSecurityService
{
    private const string PayloadSeparator = "\n";
    private const string DateTimeFormat = "O";
    
    private readonly PaymentCallbackHmacOptions _options;
    
    public PaymentCallbackHmacSecurityService(IOptions<PaymentCallbackHmacOptions> options)
    {
        _options = options.Value;
    }
    
    public string Generate(PaymentCallbackRequest request, PaymentCallbackSignatureMetadata metadata)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(metadata);

        if (string.IsNullOrWhiteSpace(_options.Secret))
            throw new InvalidOperationException("Payment callback HMAC secret is not configured.");

        var payload = BuildPayload(request, metadata);
        
        return CreateSignature(payload, _options.Secret);
    }

    public bool IsValid(PaymentCallbackRequest request, PaymentCallbackSignatureMetadata metadata)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(metadata);

        if (string.IsNullOrWhiteSpace(metadata.ProvidedSignature))
            return false;

        if (!IsTimestampValid(metadata.Timestamp))
            return false;

        var expectedSignature = Generate(request, metadata);

        return AreSignaturesEqual(expectedSignature, metadata.ProvidedSignature);
    }
    
    private static string BuildPayload(PaymentCallbackRequest request, PaymentCallbackSignatureMetadata metadata)
    {
        return string.Join(PayloadSeparator,
            metadata.Timestamp,
            metadata.Method.ToUpperInvariant(),
            metadata.Path,
            request.PaymentToken,
            request.TransactionId,
            request.PaidAtUtc.ToUniversalTime().ToString(DateTimeFormat, CultureInfo.InvariantCulture),
            request.PaymentProvider,
            request.Currency.ToUpperInvariant());
    }
    
    private static string CreateSignature(string payload, string secret)
    {
        var secretBytes = Encoding.UTF8.GetBytes(secret);
        var payloadBytes = Encoding.UTF8.GetBytes(payload);

        using var hmac = new HMACSHA256(secretBytes);
        var hash = hmac.ComputeHash(payloadBytes);

        return Convert.ToBase64String(hash);
    }
    
    private bool IsTimestampValid(string? timestamp)
    {
        if (!long.TryParse(timestamp, out var unixTimestamp))
            return false;

        var callbackTime = DateTimeOffset.FromUnixTimeSeconds(unixTimestamp);
        var now = DateTimeOffset.UtcNow;
        var tolerance = TimeSpan.FromMinutes(_options.TimestampToleranceMinutes);

        return callbackTime <= now &&
               callbackTime >= now.Subtract(tolerance);
    }
    
    private static bool AreSignaturesEqual(string expectedSignature, string providedSignature)
    {
        try
        {
            var expectedBytes = Convert.FromBase64String(expectedSignature);
            var providedBytes = Convert.FromBase64String(providedSignature);

            return CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}