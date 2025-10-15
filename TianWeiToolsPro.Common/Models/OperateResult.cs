namespace TianWeiToolsPro.Common.Models;

public struct OperateResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }


    public static OperateResult Success(string message = "操作成功")
    {
        return new OperateResult
        {
            IsSuccess = true,
            Message = message
        };
    }


    public static OperateResult Failure(string message)
    {
        return new OperateResult
        {
            IsSuccess = false,
            Message = message
        };
    }
    public OperateResult()
    {

    }
    public OperateResult(bool isSuccess, string message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }
}

public struct OperateResult<T>
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }

    public static OperateResult<T> Success(T data, string message = "操作成功")
    {
        return new OperateResult<T>
        {
            IsSuccess = true,
            Message = message,
            Data = data
        };
    }

    public static OperateResult<T> Failure(string message)
    {
        return new OperateResult<T>
        {
            IsSuccess = false,
            Message = message,
            Data = default
        };
    }

    public OperateResult()
    {

    }

    public OperateResult(bool isSuccess, string message, T data)
    {
        IsSuccess = isSuccess;
        Message = message;
        Data = data;
    }
}
