namespace HSoft.SurfllarSchool.Web.Models.Common
{
    public sealed record PagedResponse<T>(List<T> Items, int Page, int PageSize, int TotalCount);

    public sealed record IdResponse(Guid Id);

    public sealed record PhotoContent(string ContentType, byte[] Bytes);

    public sealed record FileContent(string ContentType, byte[] Bytes);

    public sealed record ProblemDetailsDto(string? Title, string? Detail, Dictionary<string, string[]>? Errors);
}
