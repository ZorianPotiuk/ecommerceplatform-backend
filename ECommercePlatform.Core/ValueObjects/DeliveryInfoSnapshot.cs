using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Results;
using System.Text.RegularExpressions;

namespace ECommercePlatform.Core.ValueObjects;

public class DeliveryInfoSnapshot : ValueObject
{
    public const int MaxRecipientNameLength = 20;
    public DeliveryMethod DeliveryMethod { get; }
    public string RecipientName { get; }
    public PhoneNumber RecipientPhoneNumber { get; }
    public decimal DeveryPrice {  get; }
    public DateOnly? EstimatedDeliveryDateUtc { get; }
    public Address? Address { get; }
    public PickupPointCode? PickupPointCode { get; }

    public static Result<DeliveryInfoSnapshot, IReadOnlyList<Error>> Create(DeliveryMethod deliveryMethod, string recipientName,
        PhoneNumber recipientPhoneNumber, decimal deveryPrice, DateOnly? estimatedDeliveryDateUtc, Address? address, PickupPointCode? pickupPointCode)
    {
        var errors = new ErrorList();

        recipientName ??= string.Empty;
        ValidateRecipientName(recipientName, errors);

        ValidateEstimatedDeliveryDate(estimatedDeliveryDateUtc, errors);

        if (Enum.IsDefined(deliveryMethod))
            ValidateDeliveryPoint(deliveryMethod,ref address,ref pickupPointCode, errors);
        else
            errors.Add(new Error(Code: "delivery_info_sanpshot.delivery_method.non_existent_value", Message: "Non existent delivery method", Field: nameof(deliveryMethod)));

        if (recipientPhoneNumber is null)
            errors.Add(new Error(Code: "delivery_info_sanpshot.recipient_phone_number.empty", Message: "PhoneNumber is required", Field: nameof(recipientPhoneNumber)));
        
        if (deveryPrice <= 0)
            errors.Add(new Error(Code: "delivery_info_sanpshot.devery_price.non_positive", Message: "DeveryPrice must be greater than 0", Field: nameof(deveryPrice)));    
        
        if (errors.Any)
            return Result.Failure<DeliveryInfoSnapshot, IReadOnlyList<Error>>(errors.Items);

        var deliverySanpshot = new DeliveryInfoSnapshot(deliveryMethod, recipientName, recipientPhoneNumber, estimatedDeliveryDateUtc, address, pickupPointCode);

        return Result.Success<DeliveryInfoSnapshot, IReadOnlyList<Error>>(deliverySanpshot);
    }

    private static void ValidateDeliveryPoint(DeliveryMethod deliveryMethod,ref Address? address,ref PickupPointCode? pickupPointCode, ErrorList errors)
    {
        if (deliveryMethod == DeliveryMethod.Courier)
        {
            if (address is null)
            {
                errors.Add(new Error(Code: "delivery_info_sanpshot.address.empty", Message: "Address is required for delivery method courier", Field: nameof(address)));
            }
            pickupPointCode = null;

        }
        else
        {
            if (pickupPointCode is null)
            {
                errors.Add(new Error(Code: "delivery_info_sanpshot.pickup_point_code.empty", Message: $"PickupPointCode is required for delivery method {deliveryMethod}", Field: nameof(pickupPointCode)));
            }
            address = null;
        }
    }

    private static void ValidateEstimatedDeliveryDate(DateOnly? estimatedDeliveryDateUtc, ErrorList errors)
    {
        if (estimatedDeliveryDateUtc is null)
            return;

        if (estimatedDeliveryDateUtc < DateOnly.FromDateTime(DateTime.UtcNow))
            errors.Add(new Error(Code: "delivery_info_sanpshot.estimated_delivery_date_utc.in_past", Message: "Delivery date can't be at the past", Field: nameof(estimatedDeliveryDateUtc)));
    }

    private static void ValidateRecipientName(string recipientName, ErrorList errors)
    {
        if (string.IsNullOrWhiteSpace(recipientName))
        {
            errors.Add(new Error(Code: "delivery_info_sanpshot.recipient_name.empty", Message: "RecipientName is required", Field: nameof(recipientName)));
            return;
        }

        if (recipientName.Length > MaxRecipientNameLength)
            errors.Add(new Error(Code: "delivery_info_sanpshot.recipient_name.too_long", Message: $"part length can't exceed {MaxRecipientNameLength} characters", Field: nameof(recipientName)));

        const string pattern = @"^[A-Za-z'-]+$";

        if (!Regex.IsMatch(recipientName, pattern))
            errors.Add(new Error(Code: "delivery_info_sanpshot.recipient_name.invalid_format", Message: "name can include only A-Z a-z letters and ' - symbols", Field: nameof(recipientName)));
    }

    private DeliveryInfoSnapshot(DeliveryMethod deliveryMethod, string recipientName,
        PhoneNumber recipientPhoneNumber, DateOnly? estimatedDeliveryDateUtc, Address? address, PickupPointCode? pickupPointCode)
    {
        DeliveryMethod = deliveryMethod;
        RecipientName = recipientName;
        RecipientPhoneNumber = recipientPhoneNumber;
        EstimatedDeliveryDateUtc = estimatedDeliveryDateUtc;
        Address = address;
        PickupPointCode = pickupPointCode;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return DeliveryMethod;
        yield return RecipientName;
        yield return RecipientPhoneNumber;
        yield return EstimatedDeliveryDateUtc;
        yield return Address;
        yield return PickupPointCode;
    }
}
