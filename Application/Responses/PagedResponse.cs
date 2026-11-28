using System.Net;

namespace Application.Responses;

public class PagedResponse<T> : ApiResponse<List<T>>
{
    public int PageNumber { get; }
    public int PageSize { get; }
    public int TotalCount { get; }
    public int TotalPages => PageSize == 0 ? 0 : (int)(((long)TotalCount + PageSize - 1) / PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public PagedResponse(
        IReadOnlyList<T> data,
        int totalCount,
        int pageNumber,
        int pageSize,
        string message = "Success")
        : base(HttpStatusCode.OK, message, data.ToList())
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    public PagedResponse(HttpStatusCode statusCode, string message)
        : base(statusCode, message)
    {
    }
}
