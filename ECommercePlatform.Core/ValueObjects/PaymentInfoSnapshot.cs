using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Results;

namespace ECommercePlatform.Core.ValueObjects;

public class PaymentInfoSnapshot : ValueObject
{
    public const int MaxTransactionIdLength = 128;
    public const int CurrencyLength = 3;

    public PaymentProvider PaymentProvider { get; }
    public string TransactionId { get; }
    public DateTime PaidAtUtc { get; }
    public string Currency { get; }

    public static Result<PaymentInfoSnapshot, IReadOnlyList<Error>> Create(
        PaymentProvider paymentProvider, string transactionId, DateTime paidAtUtc, string currency)
    {
        var errors = new ErrorList();

        if (!Enum.IsDefined(paymentProvider))
            errors.Add(new Error(
                Code: "payment.provider.non_existent_value", 
                Message: "Non existent payment provider", 
                Field: nameof(PaymentProvider)));

        transactionId = transactionId?.Trim() ?? string.Empty;
        ValidateTransactionId(transactionId, errors);

        ValidatePaidAtUtc(paidAtUtc, errors);

        currency = currency?.Trim().ToUpperInvariant() ?? string.Empty;
        ValidateCurrency(currency, errors);

        if (errors.Any)
            return Result.Failure<PaymentInfoSnapshot, IReadOnlyList<Error>>(errors.Items);

        var paymentInfoSnapshot = new PaymentInfoSnapshot(paymentProvider, transactionId, paidAtUtc, currency);

        return Result.Success<PaymentInfoSnapshot, IReadOnlyList<Error>>(paymentInfoSnapshot);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return PaymentProvider;
        yield return TransactionId;
        yield return PaidAtUtc;
        yield return Currency;
    }

    private static void ValidateTransactionId(string transactionId, ErrorList errors)
    {
        if (string.IsNullOrWhiteSpace(transactionId))
        {
            errors.Add(new Error(
                Code: "payment.transaction_id.empty", 
                Message: "Transaction id is required", 
                Field: nameof(TransactionId)));
            return;
        }

        if (transactionId.Length > MaxTransactionIdLength)
            errors.Add(new Error(
                Code: "payment.transaction_id.too_long", 
                Message: $"Transaction id length can't exceed {MaxTransactionIdLength} characters", 
                Field: nameof(TransactionId)));
    }

    private static void ValidatePaidAtUtc(DateTime paidAtUtc, ErrorList errors)
    {
        if (paidAtUtc == default)
        {
            errors.Add(new Error(
                Code: "payment.paid_at.empty", 
                Message: "Paid at date is required", 
                Field: nameof(PaidAtUtc)));
            return;
        }

        if (paidAtUtc.Kind != DateTimeKind.Utc)
            errors.Add(new Error(
                Code: "payment.paid_at.not_utc", 
                Message: "Paid at date must be UTC", 
                Field: nameof(PaidAtUtc)));
    }

    private static void ValidateCurrency(string currency, ErrorList errors)
    {
        if (string.IsNullOrWhiteSpace(currency))
        {
            errors.Add(new Error(
                Code: "payment.currency.empty", 
                Message: "Currency is required", 
                Field: nameof(Currency)));
            return;
        }

        if (currency.Length != CurrencyLength)
            errors.Add(new Error(
                Code: "payment.currency.invalid_length", 
                Message: $"Currency must contain exactly {CurrencyLength} characters", 
                Field: nameof(Currency)));
    }

    private PaymentInfoSnapshot(PaymentProvider paymentProvider, string transactionId, DateTime paidAtUtc, string currency)
    {
        PaymentProvider = paymentProvider;
        TransactionId = transactionId;
        PaidAtUtc = paidAtUtc;
        Currency = currency;
    }
}