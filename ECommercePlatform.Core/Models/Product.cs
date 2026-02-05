using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using System.Text.RegularExpressions;

namespace ECommercePlatform.Core.Models;

public class Product
{
    public const int MaxNameLength = 20;
    public const int MaxDescriptionLength = 1000;
    public Guid Id { get; }
    public string Name { get; }
    public string Description { get; }
    public int Stocks { get; }
    public Category ProductCategory { get; }
    public decimal Price { get; }
    public string? ImageUrl { get; }

    public static Result<Product> Create(
        Guid id, string name, string description, int stocks,
        Category productCategory, decimal price, string? imageUrl)
    {
        var nameValidation = IsValidName(name);

        if (!nameValidation.IsValid) return Result.Failure<Product>(nameValidation.Error);

        var descriptionValidation = IsValidDescription(description);

        if (!descriptionValidation.IsValid) return Result.Failure<Product>(descriptionValidation.Error);

        if (stocks < 0) return Result.Failure<Product>("stocks can't be less than 0");

        if (price <= 0) return Result.Failure<Product>("price should be grater than 0");

        var product = new Product(id, name, description, stocks, productCategory, price, imageUrl);

        return Result.Success(product);
    }

    private Product(
        Guid id , string name , string description , int stocks , 
        Category productCategory , decimal price , string? imageUrl)
    {
        Id = id;
        Name = name;
        Description = description;
        Stocks = stocks;
        ProductCategory = productCategory;
        Price = price;
        ImageUrl = imageUrl;
    }

    private static (bool IsValid, string Error) IsValidName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return (false, $"product name can't be empty");

        if (name.Length > MaxNameLength)
            return (false, $"product name length can't exceed {MaxNameLength} characters");

        const string pattern = @"^[a-zA-Z0-9._-]+$";

        return Regex.IsMatch(name, pattern) ? (true, string.Empty) : (false, "product name can include only A-Z a-z letters,0-9 numbers and '.' '_' - symbols");
    }

    private static (bool IsValid, string Error) IsValidDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return (false, "product description can't be empty");

        if (description.Length > MaxDescriptionLength)
            return (false, $"product description length can't exceed {MaxDescriptionLength} characters");

        return (true, string.Empty);
    }

}
