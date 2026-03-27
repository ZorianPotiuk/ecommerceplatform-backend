namespace ECommercePlatform.Logic.Dtos;

public record UserCreateDto(string Name, string Surname, string Email, string Password, int Role, string PhoneNumber, AddressDto? AddressDto);
