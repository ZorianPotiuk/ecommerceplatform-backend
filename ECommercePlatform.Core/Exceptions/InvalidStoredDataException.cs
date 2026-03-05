using ECommercePlatform.Core.Results;

namespace ECommercePlatform.Core.Exceptions;

public sealed class InvalidStoredDataException : BaseException
{
    public Guid Id { get; }

    public InvalidStoredDataException(string target, IReadOnlyList<Error> errors, Guid id)
        : base(target, errors, BuildMessage(target, errors, id))
    {
        Id = id;
    }

    private static string BuildMessage(string target, IReadOnlyList<Error> errors, Guid? id)
    {
        var idPart = id is null ? "" : $" (Id={id})";
        return $"Invalid stored data for {target}{idPart}: {Format(errors)}";
    }
}
