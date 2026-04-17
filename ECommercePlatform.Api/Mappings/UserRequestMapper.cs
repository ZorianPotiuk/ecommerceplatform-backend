using ECommercePlatform.Api.Requests;
using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Api.Mappings;

public static class UserRequestMapper
{
    public static UserUpdateDto ToDto(Guid userId, UpdateMyProfileRequest request)
    {
        return new UserUpdateDto
        {
            UserId = userId,
            Name =  request.Name,
            Surname = request.Surname,
            Email = null,
            PhoneNumber = request.PhoneNumber,
            DeliveryAddress = request.DeliveryAddress,
            RemoveDeliveryAddress = request.RemoveDeliveryAddress
        };
    }

    public static PasswordChangeDto ToDto(Guid userId, PasswordChangeRequest request)
    {
        return new PasswordChangeDto
        {
            UserId = userId,
            OldPassword = request.OldPassword,
            NewPassword  = request.NewPassword
        };
    }
}