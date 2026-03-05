using ECommercePlatform.Core.Results;

namespace ECommercePlatform.Core.Exceptions;

public abstract class BaseException : Exception
{
    public string Target { get; }
    public IReadOnlyList<Error> Errors { get; }

    protected BaseException(string target, IReadOnlyList<Error> errors, string message)
        : base(message)
    {
        Target = target;
        Errors = errors;
    }

    protected static string Format(IReadOnlyList<Error> errors)
        => string.Join("; ", errors.Select(Format));

    protected static string Format(Error e)
        => e.Field is null
            ? $"{e.Code}: {e.Message}"
            : $"{e.Code} [{e.Field}]: {e.Message}";
}
