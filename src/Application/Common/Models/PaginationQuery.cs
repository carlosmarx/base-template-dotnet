namespace BaseTemplate.Application.Common.Models;

public record PaginationQuery
{
    private int _pageSize = 20;

    public int PageNumber { get; init; } = 1;

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value > 100 ? 100 : value < 1 ? 1 : value;
    }

    public string? SortBy { get; init; }
    public string SortDirection { get; init; } = "desc";
    public string? Search { get; init; }
}
