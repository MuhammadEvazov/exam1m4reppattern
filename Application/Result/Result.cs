using System;

namespace Application.Result;

public class Result<T>
{
    public bool isSuccess { get; set; }
    public string Error { get; set; } = default!;
    public T? Data { get; set; }
    public ErrorType ErrorType { get; set; }


    public Result(T? data)
    {
        isSuccess = true;
        Data = data;
    }

    public Result(string error, ErrorType errorType)
    {
        isSuccess = false;
        Error = error;
        ErrorType = errorType;
    }

    public static Result<T> Ok(T? data) => new(data);
    public static Result<T> Fail(string error, ErrorType errorType) => new(error, errorType);
}

