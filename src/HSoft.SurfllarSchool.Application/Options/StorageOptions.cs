namespace HSoft.SurfllarSchool.Application.Options
{
    public class StorageOptions
    {
        public const string SectionName = "Storage";

        public string AttachmentsPath { get; set; } = "storage/attachments";
        public long MaxFileSizeBytes { get; set; } = 50 * 1024 * 1024;
        public string[] AllowedContentTypes { get; set; } =
        [
            "image/jpeg",
            "image/png",
            "image/webp",
            "image/gif",
            "video/mp4",
            "video/webm",
            "video/quicktime"
        ];
    }
}
