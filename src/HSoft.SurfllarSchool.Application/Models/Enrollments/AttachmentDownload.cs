namespace HSoft.SurfllarSchool.Application.Models.Enrollments
{
    public sealed record AttachmentDownload(string FileName, string ContentType, Stream Content);
}
