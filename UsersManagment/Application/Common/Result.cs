namespace Application.Common;

public struct Result<T>(T? value, bool isSuccess, int code, string exceptionMessage = "")
{
    public bool IsSuccess { get; set; } = isSuccess;
    public string? ExceptionMessage { get; set; }
    public T? Value { get; set; } = value;
    public int Code { get; set; }
}