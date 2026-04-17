using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Core.ValueObjects;
using System.Text.RegularExpressions;
using System.Xml.Linq;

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
    public bool IsActive { get; }
    public PhoneNumber UserPhoneNumber { get; }
    public Address? DeliveryAddress { get; }


    public static Result<User, IReadOnlyList<Error>> Create
        (Guid id, string name, string surname, string email, string passwordHash,
        Role userRole, bool isActive, PhoneNumber phoneNumber, Address? deliveryAddress)
    {
        var errors = new ErrorList();

        ValidateNamePart(name,nameof(Name), errors);

        ValidateNamePart(surname, nameof(Surname), errors);

        ValidateEmail(email, errors);

        if (id == Guid.Empty)
            errors.Add(new Error(Code: "user.id.empty", Message: "id is required " , Field: nameof(Id)));

        if (string.IsNullOrWhiteSpace(passwordHash))
            errors.Add(new Error(Code: "user.password.empty", Message: "password is required" , Field: nameof(PasswordHash)));

        if (!Enum.IsDefined(userRole))
            errors.Add(new Error(Code: "user.role.non_existent_value", Message: "Non existent user role",Field: nameof(UserRole)));

        if (phoneNumber is null)
            errors.Add(new Error(Code: "user.phone_number.empty", Message: "PhoneNumber is required", Field: nameof(UserPhoneNumber)));
        
        if (errors.Any)
            return Result.Failure<User, IReadOnlyList<Error>>(errors.Items);

        var user = new User(id, name, surname, email, passwordHash, userRole, isActive, phoneNumber, deliveryAddress);


        return Result.Success<User, IReadOnlyList<Error>>(user);
    }

    private static void ValidateNamePart(string namePart,string fieldName, ErrorList errors)
    {
        namePart = namePart?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(namePart))
        {
            errors.Add(new Error(Code: "user.name_part.empty", Message: $"{fieldName} part is required", Field: fieldName));
            return;
        }

        if (namePart.Length > MaxUserNamePartLength)
            errors.Add(new Error(Code: "user.name_part.too_long", Message: $"{fieldName} length can't exceed {MaxUserNamePartLength} characters", Field: fieldName));

        const string pattern = @"^[A-Za-z'-]+$";

        if (!Regex.IsMatch(namePart, pattern))
            errors.Add(new Error(Code: "user.name_part.invalid_format", Message: $"{fieldName} can include only A-Z a-z letters and ' - symbols", Field: fieldName));
    }

    private static void ValidateEmail(string email, ErrorList errorList)
    {
        email = email?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email))
        {
            errorList.Add(new Error(Code: "user.email.empty", Message: "Email can't be empty", Field: nameof(email)));
            return;
        }

        if (email.Length > MaxEmailLength)
            errorList.Add(new Error(Code: "user.email.too_long", Message: $"Email length can't exceed {MaxEmailLength} characters", Field: nameof(email)));

        int separatorIndex = email.IndexOf('@');

        if (separatorIndex <= 0)
        {
            errorList.Add(new Error(Code: "user.email.invalid_format", Message: "Email must contain a local part before '@'", Field: nameof(email)));
            return;
        }

        if (separatorIndex == email.Length - 1)
        {
            errorList.Add(new Error(Code: "user.email.invalid_format", Message: "Email must contain a domain part after '@'", Field: nameof(email)));
            return;
        }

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
       (Guid id, string name, string surname, string email, string passwordhash,
        Role userRole, bool isActive , PhoneNumber phoneNumber, Address? deliveryAddress)
    {
        Id = id;
        Name = name;
        Surname = surname;
        Email = email;
        PasswordHash = passwordhash;
        UserRole = userRole;
        IsActive = isActive;
        UserPhoneNumber = phoneNumber;
        DeliveryAddress = deliveryAddress;
    }

}
