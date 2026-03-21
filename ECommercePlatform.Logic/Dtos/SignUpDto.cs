namespace ECommercePlatform.Logic.Dtos;

public record SignUpDto(string Name, string Surname, string Email, string Password, string PhoneNumber, AddressDto? AddressDto);