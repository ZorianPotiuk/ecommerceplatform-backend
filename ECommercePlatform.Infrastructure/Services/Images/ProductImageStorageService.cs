using ECommercePlatform.Core.Interfaces;
using Microsoft.AspNetCore.Hosting;
using SkiaSharp;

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

        await ResizeAndSaveAsync(fileStream, fullPath, extension, ct);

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

    private static async Task ResizeAndSaveAsync(Stream fileStream, string fullPath, string extension, CancellationToken ct)
    {
        using var image = SKBitmap.Decode(fileStream)
            ?? throw new InvalidDataException("Invalid image data.");

        const int maxSize = 500;

        var scale = Math.Min(1d, (double)maxSize / Math.Max(image.Width, image.Height));
        var width = Math.Max(1, (int)Math.Round(image.Width * scale));
        var height = Math.Max(1, (int)Math.Round(image.Height * scale));

        using var resized = new SKBitmap(width, height);

        using (var canvas = new SKCanvas(resized))
        {
            canvas.Clear(SKColors.White);
            canvas.DrawBitmap(image, new SKRect(0, 0, width, height),
                new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None));
        }

        var format = extension switch
        {
            ".jpg" or ".jpeg" => SKEncodedImageFormat.Jpeg,
            ".png" => SKEncodedImageFormat.Png,
            ".webp" => SKEncodedImageFormat.Webp,
            _ => throw new InvalidOperationException("Unsupported image extension.")
        };

        using var encoded = resized.Encode(format, 90)
            ?? throw new InvalidOperationException("Failed to encode image.");

        await File.WriteAllBytesAsync(fullPath, encoded.ToArray(), ct);
    }
}