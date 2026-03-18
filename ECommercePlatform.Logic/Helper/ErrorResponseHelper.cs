using ECommercePlatform.Core.Results;

namespace ECommercePlatform.Logic.Helper;

public static class ErrorResponseHelper
{
    public static Dictionary<string, List<string>> ToDictionary(IEnumerable<Error> errors)
    {
        return errors
            .GroupBy(e => string.IsNullOrWhiteSpace(e.Field) ? "general" : e.Field!)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.Message).Distinct().ToList());
    }

    public static Dictionary<string, List<string>> ToDictionary(string key, string message)
    {
        return new Dictionary<string, List<string>>
        {
            [key] = new() { message }
        };
    }
}
