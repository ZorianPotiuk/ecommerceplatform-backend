using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.ValueObjects;
using System.Text.RegularExpressions;

namespace ECommercePlatform.Core.Models;

public class User
{
    public const int MaxUserNamePartLength = 20;
    public const int MaxEmailLength = 254;
    public Guid Id { get; }
    public string Name { get; }
    public string Surname { get; }
    public string Email { get; }
    public string PasswordHash { get; }
    public Role UserRole { get; }
    public PhoneNumber UserPhoneNumber { get; }
    public string? Country { get; }
    public string? Addres { get; } = null;
    public string? City { get; } = string.Empty;
    public string? Region { get; } = string.Empty;
    public PostalCode? UserPostalCode { get; } = null;

    public static Result<User, IReadOnlyList<Error>> Create
        (Guid id, string name, string surname, string email,
        string passwordhash, Role userRole, PhoneNumber phoneNumber, string country,
        string? addres, string? city, string? region, PostalCode? postalCode)
    {
        var errors = new ErrorList();

        ValidateNamePart(name, errors);

        ValidateNamePart(surname, errors);

        ValidateEmail(email, errors);

        if (!Enum.IsDefined(userRole))
            errors.Add(new Error(Code: "user.role.invalid_format", Message: "Invalid user role"));

        if (errors.Any)
            return Result.Failure<User, IReadOnlyList<Error>>(errors.Items);

        var user = new User(id, name, surname, email, passwordhash, userRole, phoneNumber, country, addres, city, region, postalCode);


        return Result.Success<User, IReadOnlyList<Error>>(user);
    }

    private static void ValidateNamePart(string namePart, ErrorList errors)
    {
        if (string.IsNullOrEmpty(namePart))
            errors.Add(new Error(Code: "user.name_part.empty", Message: "part can't be empty", Field: nameof(namePart)));

        if (namePart.Length > MaxUserNamePartLength)
            errors.Add(new Error(Code: "user.name_part.too_long", Message: $"part length can't exceed {MaxUserNamePartLength} characters", Field: nameof(namePart)));

        const string pattern = @"^[A-Za-z'-]+$";

        if (!Regex.IsMatch(namePart, pattern))
            errors.Add(new Error(Code: "user.name_part.invalid_format", Message: "name can include only A-Z a-z letters and ' - symbols", Field: nameof(namePart)));
    }

    private static void ValidateEmail(string email, ErrorList errorList)
    {
        if (string.IsNullOrEmpty(email))
            errorList.Add(new Error(Code: "user.email.epmty", Message: "Email can't be empty", Field: nameof(email)));

        if (email.Length > MaxEmailLength)
            errorList.Add(new Error(Code: "user.email.too_long", Message: $"Email length can't exceed {MaxEmailLength} characters", Field: nameof(email)));

        int separatorIndex = email.IndexOf('@');

        if (separatorIndex <= 0)
            errorList.Add(new Error(Code: "user.email.invalid_format", Message: "Email must contain a local part before '@'", Field: nameof(email)));

        if (separatorIndex == email.Length - 1)
            errorList.Add(new Error(Code: "user.email.invalid_format", Message: "Email must contain a domain part after '@'", Field: nameof(email)));

        string localPart = email[..separatorIndex];
        string domain = email[(separatorIndex + 1)..];

        if (!domain.Contains('.'))
            errorList.Add(new Error(Code: "user.email.invalid_format", Message: "Email domain must contain a '.'", Field: nameof(email)));

        const string pattern = @"^[a-zA-Z0-9._-]+$";

        if (!Regex.IsMatch(localPart, pattern))
            errorList.Add(new Error(Code: "user.email.invalid_format", Message: "Email local part contains invalid characters", Field: nameof(email)));

        if (!Regex.IsMatch(domain, pattern))
            errorList.Add(new Error(Code: "user.email.invalid_format", Message: "Email domain contains invalid characters", Field: nameof(email)));

    }

    private User
       (Guid id, string name, string surname, string email,
       string passwordhash, Role userRole, PhoneNumber phoneNumber, string country,
       string? addres, string? city, string? region, PostalCode? postalCode)
    {
        Id = id;
        Name = name;
        Surname = surname;
        Email = email;
        PasswordHash = passwordhash;
        UserRole = userRole;
        UserPhoneNumber = phoneNumber;
        Country = country;
        Addres = addres;
        City = city;
        Region = region;
        UserPostalCode = postalCode;
    }

}
