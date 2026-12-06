using Microsoft.AspNetCore.Mvc;

namespace SweetShop.Application.Common;

public class ServiceResult
{
    public bool IsSuccess { get; protected set; }

    public int StatusCode { get; protected set; }

    public string? Message { get; protected set; }

    public static ServiceResult Ok() =>
        new() { IsSuccess = true, StatusCode = 200 };

    public static ServiceResult Ok(string message) =>
        new() { IsSuccess = true, StatusCode = 200, Message = message };

    public static ServiceResult NoContent() =>
        new() { IsSuccess = true, StatusCode = 204 };

    public static ServiceResult BadRequest(string message) =>
        new() { IsSuccess = false, StatusCode = 400, Message = message };

    public static ServiceResult Unauthorized(string message) =>
        new() { IsSuccess = false, StatusCode = 401, Message = message };

    public static ServiceResult NotFound(string message) =>
        new() { IsSuccess = false, StatusCode = 404, Message = message };

    public virtual IActionResult ToActionResult()
    {
        if (StatusCode == 204)
            return new NoContentResult();

        if (IsSuccess)
            return new ObjectResult(Message is null ? null : new { message = Message }) { StatusCode = StatusCode };

        return new ObjectResult(new { message = Message }) { StatusCode = StatusCode };
    }
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; private set; }

    public static ServiceResult<T> Ok(T data) =>
        new() { IsSuccess = true, StatusCode = 200, Data = data };

    public static ServiceResult<T> Created(T data) =>
        new() { IsSuccess = true, StatusCode = 201, Data = data };

    public new static ServiceResult<T> BadRequest(string message) =>
        new() { IsSuccess = false, StatusCode = 400, Message = message };

    public new static ServiceResult<T> Unauthorized(string message) =>
        new() { IsSuccess = false, StatusCode = 401, Message = message };

    public new static ServiceResult<T> NotFound(string message) =>
        new() { IsSuccess = false, StatusCode = 404, Message = message };

    public override IActionResult ToActionResult()
    {
        if (StatusCode == 204)
            return new NoContentResult();

        if (IsSuccess)
            return new ObjectResult(Data) { StatusCode = StatusCode };

        return new ObjectResult(new { message = Message }) { StatusCode = StatusCode };
    }
}
