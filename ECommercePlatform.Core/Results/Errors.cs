namespace ECommercePlatform.Core.Results;

public sealed class ErrorList 
{
    public IReadOnlyList<Error> Items => _errors;

    private readonly List<Error> _errors = new();

    public bool Any => _errors.Count > 0;

    public void Add(Error error) => _errors.Add(error);

    public void AddRange(IEnumerable<Error> errors) => _errors.AddRange(errors);
}

public readonly record struct Error(string Code, string Message, string? Field = null); 