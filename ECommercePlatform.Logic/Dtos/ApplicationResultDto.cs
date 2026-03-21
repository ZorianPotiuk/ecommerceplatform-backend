using ECommercePlatform.Logic.Enums;

namespace ECommercePlatform.Logic.Dtos;

public sealed class ApplicationResultDto<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public ResultStatus Status { get; }
    public Dictionary<string, List<string>>? Errors { get; }

    private ApplicationResultDto(bool isSuccess, T? value, ResultStatus status, Dictionary<string, List<string>>? errors)
    {
        IsSuccess = isSuccess;
        Value = value;
        Status = status;
        Errors = errors;
    }

    public static ApplicationResultDto<T> Success(T value, ResultStatus status) =>
        new(true, value, status, null);
    
    public static ApplicationResultDto<T> SuccessNoContent() =>
        new(true, default, ResultStatus.SuccessNoContent, null);
    
    public static ApplicationResultDto<T> Failure(
        ResultStatus status,
        Dictionary<string, List<string>> errors) =>
        new(false, default, status, errors);
    
    public static ApplicationResultDto<T> FailureNoContent(
        ResultStatus status) =>
        new(false, default, status, null);
}
