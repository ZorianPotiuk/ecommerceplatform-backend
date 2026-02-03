using CSharpFunctionalExtensions;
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
    public PhoneNumber UserPhoneNumber { get; }
    public string? Country { get; }
    public string? Address { get; } = null;
    public string? City { get; } = string.Empty;
    public string? Region { get; } = string.Empty ;
    public PostalCode? UserPostalCode { get; } = null ;

    private User
        (Guid id , string name , string surname, string email ,
        string passwordhash , PhoneNumber phoneNumber , string country ,
        string? addres , string? city , string? region , PostalCode? postalCode)
    {
        Id = id ;
        Name = name ;
        Surname = surname ;
        Email = email ;
        PasswordHash = passwordhash ;
        UserPhoneNumber = phoneNumber ;
        Country = country ;
        Address = country ;
        City = city ;
        Region = region ;
        UserPostalCode = postalCode ;
    }

    public static Result<User> Create
        (Guid id, string name, string surname, string email,
        string passwordhash, PhoneNumber phoneNumber, string country,
        string? addres, string? city, string? region, PostalCode? postalCode)
    {
        var nameValidation = IsValidNamePart(name);
        
        if (!nameValidation.IsValid) return Result.Failure<User>(nameof(name) + nameValidation.Error);
        
        var surnameValidation = IsValidNamePart(surname);

        if (!surnameValidation.IsValid) return Result.Failure<User>(nameof(surname) + surnameValidation.Error);

        var emailValidation = IsValidEmail(email);

        if (!emailValidation.IsValid) return Result.Failure<User>(emailValidation.Error);

        var user = new User(id, name, surname, email, passwordhash, phoneNumber, country, addres, city, region, postalCode);

        return Result.Success(user);
    }

    private static (bool IsValid, string Error) IsValidNamePart(string namePart) 
    { 
        if (string.IsNullOrEmpty(namePart) ) 
            return (false ,"part can't be empty");

        if (namePart.Length > MaxUserNamePartLength) 
            return (false ,$"part length can't exceed {MaxUserNamePartLength} characters");

        const string pattern = @"^[A-Za-z'-]+$";
        
        return Regex.IsMatch(namePart, pattern) ? (true,string.Empty) : (false, "name can include only A-Z a-z letters and ' - symbols");
    }

    private static (bool IsValid, string Error) IsValidEmail(string email)
    {
        if(string.IsNullOrEmpty(email)) 
            return (false, "Email can't be empty");

        if (email.Length > MaxEmailLength) 
            return (false, $"Email length can't exceed {MaxEmailLength} characters");

        int separatorIndex = email.IndexOf('@');

        if (separatorIndex <= 0)
            return (false, "Email must contain a local part before '@'");

        if (separatorIndex == email.Length - 1)
            return (false, "Email must contain a domain part after '@'");

        string localPart = email[..separatorIndex];
        string domain = email[(separatorIndex + 1)..];

        if (!domain.Contains('.'))
            return (false, "Email domain must contain a '.'");

        const string pattern = @"^[a-zA-Z0-9._-]+$";

        if (!Regex.IsMatch(localPart, pattern))
            return (false, "Email local part contains invalid characters");

        if (!Regex.IsMatch(domain, pattern))
            return (false, "Email domain contains invalid characters");

        return (true, string.Empty);
    }
        
    
}
