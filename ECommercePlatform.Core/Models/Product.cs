using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Primitives;
using ECommercePlatform.Core.Results;
using System.Text.RegularExpressions;

namespace ECommercePlatform.Core.Models;

public class Product
{
    public const int MaxProductNameLength = 20;
    public const int MaxDescriptionLength = 1000;
    public const uint MaxWeightGramsValue = 5000;
    public static Dimensions MaxDimensionsMillimetersValues = new(length: 1200 , width: 600 , height: 600);
    public Guid Id { get; }
    public string Name { get; }
    public string Description { get; }
    public int Stocks { get; }
    public Category ProductCategory { get; }
    public decimal Price { get; }
    public uint WeightGrams { get; }
    public Dimensions DimensionsMillimeters { get; }
    public string? ImageUrl { get; private set;}

    public static Result<Product, IReadOnlyList<Error>> Create(
      Guid id, string name, string description, int stocks,
      Category productCategory, decimal price, uint weightGrams,
      Dimensions dimensions, string? imageUrl) 
    {
        var errors = new ErrorList();
        
        name = name?.Trim() ?? string.Empty;
        ValidateName(name, errors);

        ValidateDescription(description, errors);

        ValidateWeightGrams (weightGrams, errors);

        ValidateDimensions(dimensions, errors);

        if (id == Guid.Empty)
            errors.Add(new Error(Code: "product.id.empty", Message: "id is required "));

        if (stocks < 0)
            errors.Add(new Error(Code: "product.stocks.negative", Message: "Stocks can't be less than 0", Field: nameof(stocks)));

        if (price <= 0)
            errors.Add(new Error(Code: "product.price.non_positive", Message: "Price must be greater than 0", Field: nameof(price)));

        if (!Enum.IsDefined(productCategory))
            errors.Add(new Error(Code: "product.category.non_existent_value", Message: "Non existent product category", Field: nameof(productCategory)));

        if (errors.Any)
            return Result.Failure<Product, IReadOnlyList<Error>>(errors.Items);

        var product = new Product(id, name, description, stocks, productCategory, price, weightGrams, dimensions, imageUrl);

        return Result.Success<Product, IReadOnlyList<Error>>(product);
    }

    public bool AddImageUrl(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return false;
        ImageUrl = imageUrl;
        return true;
    }
    
    private static void ValidateDimensions(Dimensions dimensions, ErrorList errors)
    {
        if (Dimensions.HasAnyZero(dimensions))
        {
            errors.Add(new Error(Code: "product.dimensions_millimeters.dimension_zero",Message: $"no dimension field can be zero ",Field: nameof(dimensions)));
        }    

        if (Dimensions.ExceedOne(dimensions, MaxDimensionsMillimetersValues))
            errors.Add(new Error(Code: "product.dimensions_millimeters.invalid_dimension",
                Message: $"Dimension exceed allowed values : length - {MaxDimensionsMillimetersValues.Length},Width - {MaxDimensionsMillimetersValues.Width},height - {MaxDimensionsMillimetersValues.Height}",
                Field: nameof(dimensions)));
    }

    private static void ValidateWeightGrams(uint weightGrams, ErrorList errors)
    {
        if (weightGrams == 0)
            errors.Add(new Error(Code: "product.weight_grams.zero", Message: "Weight can't be 0", Field: nameof(weightGrams)));

        if (weightGrams > MaxWeightGramsValue)
            errors.Add(new Error(Code: "product.weight_grams.too_large", Message: $"weight can't be larger {MaxWeightGramsValue}", Field: nameof(weightGrams)));
    }

    private static void ValidateName(string name, ErrorList errors)
    {
        if (string.IsNullOrEmpty(name))
        {
            errors.Add(new Error(Code: "product.name.empty", Message: "Product name can't be empty", Field: nameof(name)));
            return;
        }

        if (name.Length > MaxProductNameLength)
            errors.Add(new Error(Code: "product.name.too_long", Message: $"Product name length can't exceed {MaxProductNameLength} characters", Field: nameof(name)));

        const string pattern = @"^[a-zA-Z0-9._ -]+$";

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

    private Product(
      Guid id, string name, string description, int stocks,
      Category productCategory, decimal price, uint weightGrams,
      Dimensions dimensions, string? imageUrl)
    {
        Id = id;
        Name = name;
        Description = description;
        Stocks = stocks;
        ProductCategory = productCategory;
        Price = price;
        WeightGrams = weightGrams;
        DimensionsMillimeters = dimensions;
        ImageUrl = imageUrl;
    }

}
