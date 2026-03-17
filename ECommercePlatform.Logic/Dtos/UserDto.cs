namespace ECommercePlatform.Logic.Dtos;

public record UserDto(string Name, string Surname, string Email, string Password, int role, string PhoneNumber, AddressDto? AddressDto);
