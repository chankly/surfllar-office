namespace HSoft.SurfllarSchool.Application.Options
{
    public class StorageOptions
    {
        public const string SectionName = "Storage";

        public string AttachmentsPath { get; set; } = "storage/attachments";
        public string MonitorsPhotosPath { get; set; } = "storage/monitors";
        public string StudentsPhotosPath { get; set; } = "storage/students";
        public long MaxFileSizeBytes { get; set; } = 50 * 1024 * 1024;
        public long MaxPhotoSizeBytes { get; set; } = 10 * 1024 * 1024;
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
        public string[] AllowedPhotoContentTypes { get; set; } =
        [
            "image/jpeg",
            "image/png",
            "image/webp",
            "image/gif"
        ];
    }
}
