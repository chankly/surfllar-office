namespace HSoft.SurfllarSchool.Application.Models.Common
{
    public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
}
