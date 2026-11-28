using System.Net;

namespace Application.Responses;

public class ApiResponse<T>
{
    public HttpStatusCode StatusCode { get; set; }
    public bool Success => (int)StatusCode < 400;
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = [];

    public ApiResponse(HttpStatusCode statusCode, string message, T data)
    {
        StatusCode = statusCode;
        Message = message;
        Data = data;
    }

    public ApiResponse(HttpStatusCode statusCode, string message)
    {
        StatusCode = statusCode;
        Message = message;
    }
}
