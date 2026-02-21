using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using System.Text.RegularExpressions;

namespace ECommercePlatform.Core.Models;

public class Product
{
    public const int MaxProducNameLength = 20;
    public const int MaxDescriptionLength = 1000;
    public Guid Id { get; }
    public string Name { get; }
    public string Description { get; }
    public int Stocks { get; }
    public Category ProductCategory { get; }
    public decimal Price { get; }
    public string? ImageUrl { get; }

    public static Result<Product, IReadOnlyList<Error>> Create(
      Guid id, string name, string description, int stocks,
      Category productCategory, decimal price, string? imageUrl)
    {
        var errors = new ErrorList();

        ValidateName(name, errors);

        ValidateDescription(description, errors);

        if (stocks < 0)
            errors.Add(new Error(Code: "product.stocks.negative", Message: "Stocks can't be less than 0", Field: nameof(stocks)));

        if (price <= 0)
            errors.Add(new Error(Code: "product.price.non_positive", Message: "Price must be greater than 0", Field: nameof(price)));

        if (!Enum.IsDefined(productCategory))
            errors.Add(new Error(Code: "product.category.invalid_format", Message: "Invalid product category", Field: nameof(productCategory)));

        if (errors.Any)
            return Result.Failure<Product, IReadOnlyList<Error>>(errors.Items);

        var product = new Product(id, name, description, stocks, productCategory, price, imageUrl);

        return Result.Success<Product, IReadOnlyList<Error>>(product);
    }

    private Product(
        Guid id, string name, string description, int stocks,
        Category productCategory, decimal price, string? imageUrl)
    {
        Id = id;
        Name = name;
        Description = description;
        Stocks = stocks;
        ProductCategory = productCategory;
        Price = price;
        ImageUrl = imageUrl;
    }

    private static void ValidateName(string name, ErrorList errors)
    {
        if (string.IsNullOrEmpty(name))
            errors.Add(new Error(Code: "product.name.empty", Message: "Product name can't be empty", Field: nameof(name)));

        if (name.Length > MaxProducNameLength)
            errors.Add(new Error(Code: "product.name.too_long", Message: $"Product name length can't exceed {MaxProducNameLength} characters", Field: nameof(name)));

        const string pattern = @"^[a-zA-Z0-9._-]+$";

        if (!Regex.IsMatch(name, pattern))
            errors.Add(new Error(Code: "product.name.invalid_format", Message: "Product name can include only A-Z a-z letters, 0-9 numbers and '.' '_' '-' symbols", Field: nameof(name)));
    }

    private static void ValidateDescription(string description, ErrorList errors)
    {
        if (string.IsNullOrWhiteSpace(description))
            errors.Add(new Error(Code: "product.description.empty", Message: "Product description can't be empty", Field: nameof(description)));

        if (description.Length > MaxDescriptionLength)
            errors.Add(new Error(Code: "product.description.too_long", Message: $"Product description length can't exceed {MaxDescriptionLength} characters", Field: nameof(description)));
    }

}
