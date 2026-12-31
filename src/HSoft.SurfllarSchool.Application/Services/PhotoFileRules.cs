using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Options;

namespace HSoft.SurfllarSchool.Application.Services
{
    internal static class PhotoFileRules
    {
        public static AppError? Validate(long sizeBytes, string contentType, StorageOptions storageOptions)
        {
            if (sizeBytes <= 0 || sizeBytes > storageOptions.MaxPhotoSizeBytes)
                return AppError.BadRequest($"Photo size must be between 1 and {storageOptions.MaxPhotoSizeBytes} bytes.");

            if (!IsAllowedContentType(contentType, storageOptions.AllowedPhotoContentTypes))
                return AppError.BadRequest("Photo content type is not allowed.");

            return null;
        }

        public static string ResolveExtension(string contentType, string fileName)
        {
            var extensionByContentType = contentType.ToLowerInvariant() switch
            {
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                "image/webp" => ".webp",
                "image/gif" => ".gif",
                _ => string.Empty
            };

            if (extensionByContentType.Length > 0)
                return extensionByContentType;

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (extension.Length > 11 || extension.Any(c => !char.IsLetterOrDigit(c) && c != '.'))
                return string.Empty;

            return extension;
        }

        public static string GetContentType(string storedPath) => Path.GetExtension(storedPath).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            ".gif" => "image/gif",
            _ => "application/octet-stream"
        };

        private static bool IsAllowedContentType(string contentType, string[] allowedContentTypes)
        {
            if (allowedContentTypes.Length > 0)
                return allowedContentTypes.Any(t => string.Equals(t, contentType, StringComparison.OrdinalIgnoreCase));

            return contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase);
        }
    }
}
