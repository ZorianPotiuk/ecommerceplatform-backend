using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Services.Products;
using ECommercePlatform.Logic.Services.Products.Books;
using ECommercePlatform.Logic.Services.Users;

namespace ECommercePlatform.Api.Bootstrap;

public sealed class DemoDataSeeder
{
    private readonly IUserRepository _userRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserService _userService;
    private readonly IProductService _productService;
    private readonly IBookService _bookService;
    private readonly ILogger<DemoDataSeeder> _logger;

    public DemoDataSeeder(
        IUserRepository userRepository,
        IProductRepository productRepository,
        IUserService userService,
        IProductService productService,
        IBookService bookService,
        ILogger<DemoDataSeeder> logger)
    {
        _userRepository = userRepository;
        _productRepository = productRepository;
        _userService = userService;
        _productService = productService;
        _bookService = bookService;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Starting demo data seed.");

        await SeedUsersAsync(ct);
        await SeedProductsAsync(ct);
        await SeedBooksAsync(ct);

        _logger.LogInformation("Demo data seed completed.");
    }

    private async Task SeedUsersAsync(CancellationToken ct)
    {
        await SeedUserAsync(
            new UserCreateDto(
                "Admin",
                "Demo",
                "admin@bookish.demo",
                "DemoAdmin123!",
                (int)Role.Administrator,
                true,
                "+48123123123",
                new AddressDto(
                    "Poland",
                    "Warsaw",
                    "Marszalkowska 10",
                    "00-001",
                    "Mazowieckie",
                    "12",
                    null)),
            ct);

        await SeedUserAsync(
            new UserCreateDto(
                "Employee",
                "Demo",
                "employee@bookish.demo",
                "DemoEmployee123!",
                (int)Role.Employer,
                true,
                "+48123123124",
                null),
            ct);

        await SeedUserAsync(
            new UserCreateDto(
                "Customer",
                "Demo",
                "customer@bookish.demo",
                "DemoCustomer123!",
                (int)Role.Customer,
                true,
                "+48123123125",
                new AddressDto(
                    "Poland",
                    "Krakow",
                    "Dluga 25",
                    "30-001",
                    "Malopolskie",
                    null,
                    "Demo delivery address.")),
            ct);
    }

    private async Task SeedProductsAsync(CancellationToken ct)
    {
        await SeedProductAsync(
            new ProductCreateDto(
                "ReadingLamp",
                "Compact desk lamp for evening reading.",
                20,
                89.99m,
                450,
                170,
                120,
                350,
                null,
                null),
            ct);

        await SeedProductAsync(
            new ProductCreateDto(
                "CanvasTote",
                "Reusable canvas tote bag for books and daily essentials.",
                35,
                29.99m,
                180,
                380,
                120,
                420,
                null,
                null),
            ct);

        await SeedProductAsync(
            new ProductCreateDto(
                "BookStand",
                "Adjustable wooden stand for comfortable reading.",
                15,
                64.99m,
                700,
                280,
                210,
                45,
                null,
                null),
            ct);
    }

    private async Task SeedBooksAsync(CancellationToken ct)
    {
        await SeedBookAsync(
            new BookCreateDto
            {
                Product = new ProductCreateDto(
                    "Dune",
                    "Classic science-fiction novel by Frank Herbert.",
                    18,
                    49.99m,
                    530,
                    210,
                    140,
                    38,
                    null,
                    null),
                Book = new BookDto
                {
                    Author = "Frank Herbert",
                    Genres = ["Science fiction", "Adventure"],
                    Language = "English",
                    PublicationYear = 1965,
                    Publisher = "Chilton",
                    Pages = 412,
                    PrimaryIsbn = "9780441172719"
                }
            },
            ct);

        await SeedBookAsync(
            new BookCreateDto
            {
                Product = new ProductCreateDto(
                    "CleanCode",
                    "Practical guide to writing maintainable software.",
                    14,
                    59.99m,
                    780,
                    230,
                    180,
                    42,
                    null,
                    null),
                Book = new BookDto
                {
                    Author = "Robert Martin",
                    Genres = ["Programming", "Software"],
                    Language = "English",
                    PublicationYear = 2008,
                    Publisher = "PrenticeHall",
                    Pages = 464,
                    PrimaryIsbn = "9780132350884"
                }
            },
            ct);
    }

    private async Task SeedUserAsync(UserCreateDto dto, CancellationToken ct)
    {
        if (await _userRepository.GetByEmailAsync(dto.Email, ct) is not null)
            return;

        var result = await _userService.Create(dto, ct);

        EnsureSuccess(result, $"Demo user '{dto.Email}'");
    }

    private async Task SeedProductAsync(ProductCreateDto dto, CancellationToken ct)
    {
        if (await ProductExistsAsync(dto.Name, ct))
            return;

        var result = await _productService.Create(dto, ct);

        EnsureSuccess(result, $"Demo product '{dto.Name}'");
    }

    private async Task SeedBookAsync(BookCreateDto dto, CancellationToken ct)
    {
        if (await ProductExistsAsync(dto.Product.Name, ct))
            return;

        var result = await _bookService.Create(dto, ct);

        EnsureSuccess(result, $"Demo book '{dto.Product.Name}'");
    }

    private async Task<bool> ProductExistsAsync(string name, CancellationToken ct)
    {
        var (products, _) = await _productRepository.GetAllByNameAsync(name, 1, 250, ct);

        return products.Any(product =>
            string.Equals(product.Name, name, StringComparison.Ordinal));
    }

    private static void EnsureSuccess<T>(ApplicationResultDto<T> result, string operation)
    {
        if (result.IsSuccess)
            return;

        var errors = result.Errors is null
            ? "No error details were returned."
            : string.Join(
                "; ",
                result.Errors.SelectMany(pair =>
                    pair.Value.Select(message => $"{pair.Key}: {message}")));

        throw new InvalidOperationException($"{operation} failed. {errors}");
    }
}