using System.Net.Http.Json;
using System.Text.Json;
using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;

namespace ECommercePlatform.Infrastructure.Helpers;

internal static class HttpClientHelper
{
    public static async Task<Result<HttpResponseMessage>> TryPostAsJsonAsync<TRequest>(
        string providerName, string endpoint, ILogger logger, HttpClient httpClient,
        TRequest request, CancellationToken ct)
    {
        try
        {
            var response = await httpClient.PostAsJsonAsync(endpoint, request, ct);
            return Result.Success(response);
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "{ProviderName} call failed. Request: {Request}",
                providerName, JsonSerializer.Serialize(request));
            return Result.Failure<HttpResponseMessage>($"{providerName} call failed.");
        }
        catch (TaskCanceledException exception) when (!ct.IsCancellationRequested)
        {
            logger.LogError(exception, "{ProviderName} call timed out. Request: {Request}",
                providerName, JsonSerializer.Serialize(request));
            return Result.Failure<HttpResponseMessage>($"{providerName} call timed out.");
        }
    }
    
    public static async Task<Result<TResponse?>> TryReadFromJsonAsync<TResponse>(
        string providerName, ILogger logger, HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            var responseBody = await response.Content.ReadFromJsonAsync<TResponse>(cancellationToken: ct);
            return Result.Success(responseBody);
        }
        catch (JsonException exception)
        {
            logger.LogError(exception, "{ProviderName} returned invalid JSON response.", providerName);
            return Result.Failure<TResponse?>($"{providerName} returned invalid JSON response.");
        }
        catch (NotSupportedException exception)
        {
            logger.LogError(exception, "{ProviderName} returned unsupported content type.", providerName);
            return Result.Failure<TResponse?>($"{providerName} returned unsupported content type.");
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "{ProviderName} response body could not be read.", providerName);
            return Result.Failure<TResponse?>($"{providerName} response body could not be read.");
        }
        catch (TaskCanceledException exception) when (!ct.IsCancellationRequested)
        {
            logger.LogError(exception, "{ProviderName} response body reading timed out.", providerName);
            return Result.Failure<TResponse?>($"{providerName} response body reading timed out.");
        }
    }
    
    public static async Task<Result<TResponse>> PostAndReadJsonAsync<TRequest, TResponse>(
        string providerName, string endpoint, ILogger logger, HttpClient httpClient,
        TRequest request, CancellationToken ct)
    {
        var sendResult = await TryPostAsJsonAsync(providerName, endpoint, logger, httpClient, request, ct);
        
        if (sendResult.IsFailure)
            return Result.Failure<TResponse>(sendResult.Error);

        using var response = sendResult.Value;

        if (!response.IsSuccessStatusCode)
        {
            var errorBodyResult = await TryReadAsStringAsync(providerName, logger, response, ct);
            var errorBody = errorBodyResult.IsSuccess ? errorBodyResult.Value : errorBodyResult.Error;

            logger.LogError(
                "{ProviderName} returned non-success status code {StatusCode}. Body: {Body}. Request: {Request}",
                providerName, response.StatusCode, errorBody, JsonSerializer.Serialize(request));

            return Result.Failure<TResponse>($"{providerName} returned non-success response.");
        }

        var readResult = await TryReadFromJsonAsync<TResponse>(providerName, logger, response, ct);
        
        if (readResult.IsFailure)
            return Result.Failure<TResponse>(readResult.Error);

        if (readResult.Value is null)
        {
            logger.LogError("{ProviderName} returned empty response body. Request: {Request}",
                providerName, JsonSerializer.Serialize(request));

            return Result.Failure<TResponse>($"{providerName} returned empty response.");
        }

        return Result.Success(readResult.Value);
    }
    
    private static async Task<Result<string>> TryReadAsStringAsync(
        string providerName, ILogger logger, HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            return Result.Success(body);
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "{ProviderName} response body could not be read.", providerName);
            return Result.Failure<string>($"{providerName} response body could not be read.");
        }
        catch (TaskCanceledException exception) when (!ct.IsCancellationRequested)
        {
            logger.LogError(exception, "{ProviderName} response body reading timed out.", providerName);
            return Result.Failure<string>($"{providerName} response body reading timed out.");
        }
    }
}