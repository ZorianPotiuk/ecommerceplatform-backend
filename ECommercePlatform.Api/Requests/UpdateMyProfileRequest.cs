using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Api.Requests;

public record UpdateMyProfileRequest(string? Name ,string? Surname, 
     string? PhoneNumber , AddressDto? DeliveryAddress , bool RemoveDeliveryAddress);
