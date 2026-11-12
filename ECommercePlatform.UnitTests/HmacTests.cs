using ECommercePlatform.Core.Contracts.Providers.Payment;
using ECommercePlatform.Infrastructure.Services.Payments.Security.CallbackHmac;
using Microsoft.Extensions.Options;
namespace ECommercePlatform.UnitTests;
public class HmacTests
{
    private const string Path = "/api/orders/payment/fake-provider/callback";
    private static PaymentCallbackHmacSecurityService Service(string secret = "test-only-hmac-secret") 
        => new(Options.Create(new PaymentCallbackHmacOptions { Secret = secret, TimestampToleranceMinutes = 5 }));
    private static PaymentCallbackRequest Body() 
        => new("pay_test", "tx_test", new DateTime(2023,11,14,22,13,20,DateTimeKind.Utc), "FakeProvider", "PLN");
    private static PaymentCallbackSignatureMetadata Meta(string timestamp, string? signature = null, string path = Path, string method = "POST") 
        => new() { Timestamp = timestamp, ProvidedSignature = signature, Path = path, Method = method };
    private static string Now() => DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(System.Globalization.CultureInfo.InvariantCulture);
    [Fact] public void Matches_independently_calculated_known_vector()
    {
        // Fixed expected value calculated independently with HMACsecret "test-only-hmac-secret" 
        Assert.Equal("W7oYR5luuE4DqW9BWlhElVmF7Lcp1EM7GqavDcrnRb8=", Service().Generate(Body(), Meta("1700000000")));
    }

    [Fact] public void Valid_signed_callback_is_accepted()
    {
        var t = Now(); 
        var s = Service(); 
        Assert.True(s.IsValid(Body(), Meta(t, s.Generate(Body(), Meta(t)))));
    }

    [Theory] [InlineData("token")] [InlineData("transaction")] [InlineData("paidAt")] 
    [InlineData("provider")] [InlineData("currency")] [InlineData("path")] [InlineData("method")]
    public void Signed_fields_cannot_be_changed(string field)
    {
        var s = Service(); 
        var t = Now(); var b = Body(); 
        var signature = s.Generate(b, Meta(t));
        var changed = field 
            switch { 
                "token" => b with { PaymentToken = "other" },
                "transaction" => b with { TransactionId = "other" }, 
                "paidAt" => b with { PaidAtUtc = b.PaidAtUtc.AddSeconds(1) }, 
                "provider" => b with { PaymentProvider = "Other" }, 
                "currency" => b with { Currency = "EUR" }, _ => b };

        Assert.False(s.IsValid(changed, Meta(t, signature, 
            field == "path" ? "/other" : Path, field == "method" ? "GET" : "POST")));
    }

    [Theory] [InlineData(-600)] [InlineData(600)]
    public void Expired_or_future_timestamp_is_rejected(int offset)
    {
        var s = Service(); var t = DateTimeOffset.UtcNow.AddSeconds(offset).ToUnixTimeSeconds().ToString();
        Assert.False(s.IsValid(Body(), Meta(t, s.Generate(Body(), Meta(t)))));
    }

    [Theory] [InlineData(null)] [InlineData("")] [InlineData("not-base64!")] [InlineData("YQ==")]
    public void Missing_or_malformed_signature_is_rejected(string? signature) 
        => Assert.False(Service().IsValid(Body(), Meta(Now(), signature)));
    
    [Theory] [InlineData(null)] [InlineData("")] [InlineData("abc")]
    public void Invalid_timestamp_is_rejected(string? timestamp) 
        => Assert.False(Service().IsValid(Body(), Meta(timestamp!, "YQ==")));
   
    [Fact] public void Wrong_key_is_rejected()
    {
        var t = Now(); 
        Assert.False(Service().IsValid(Body(), Meta(t, Service("different-key").Generate(Body(), Meta(t)))));
    }
}
