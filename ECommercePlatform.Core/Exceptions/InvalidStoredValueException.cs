using ECommercePlatform.Core.Results;

namespace ECommercePlatform.Core.Exceptions;

public sealed class InvalidStoredValueException : BaseException
{
    public InvalidStoredValueException(string target, IReadOnlyList<Error> errors)
        : base(target, errors, BuildMessage(target, errors)) { }

    private static string BuildMessage(string target, IReadOnlyList<Error> errors)
        => $"Invalid stored value for {target}: {Format(errors)}";
}