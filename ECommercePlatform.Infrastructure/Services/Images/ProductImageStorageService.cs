using ECommercePlatform.Core.Interfaces;
using Microsoft.AspNetCore.Hosting;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace ECommercePlatform.Infrastructure.Services.Images;

public class ProductImageStorageService : IProductImageStorageService
{
    private static readonly HashSet<string> AllowedExtensions =
    [
        ".jpg", ".jpeg", ".png", ".webp"
    ];

    private readonly IWebHostEnvironment _environment;

    public ProductImageStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> SaveAsync(Stream fileStream, string fileName, CancellationToken ct)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
            throw new InvalidOperationException("Unsupported image extension.");

        const string productImagesFolder = "wwwroot/images/products";

        var uploadsRoot = Path.Combine(_environment.ContentRootPath, productImagesFolder);
       
        Directory.CreateDirectory(uploadsRoot);

        var generatedFileName = $"{Guid.NewGuid()}{extension}";
        
        var fullPath = Path.Combine(uploadsRoot, generatedFileName);
        
        using var image = await Image.LoadAsync(fileStream, ct);
        
        image.Mutate(x => x.Resize(new ResizeOptions
        {
            Size = new Size(500, 500), 
            Mode = ResizeMode.Max
        }));

        await image.SaveAsync(fullPath, ct);
        
        return $"/images/products/{generatedFileName}";
    }

    public Task DeleteAsync(string imagePath, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
            return Task.CompletedTask;

        var relativePath = imagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
       
        var fullPath = Path.Combine(_environment.WebRootPath, relativePath);

        if (File.Exists(fullPath)) File.Delete(fullPath);

        return Task.CompletedTask;
    }
}