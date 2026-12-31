using HSoft.SurfllarSchool.Application.Options;
using HSoft.SurfllarSchool.Application.Services;
using Microsoft.Extensions.Options;

namespace HSoft.SurfllarSchool.Api.Infrastructure.Storage
{
    public sealed class LocalFileStorage : IFileStorage
    {
        private readonly Dictionary<StorageArea, string> _rootPaths;

        public LocalFileStorage(IOptions<ApplicationOptions> options, IHostEnvironment environment)
        {
            var storageOptions = options.Value.StorageOptions;

            _rootPaths = new Dictionary<StorageArea, string>
            {
                [StorageArea.Attachments] = ResolvePath(environment.ContentRootPath, storageOptions.AttachmentsPath, "storage/attachments"),
                [StorageArea.MonitorPhotos] = ResolvePath(environment.ContentRootPath, storageOptions.MonitorsPhotosPath, "storage/monitors"),
                [StorageArea.StudentPhotos] = ResolvePath(environment.ContentRootPath, storageOptions.StudentsPhotosPath, "storage/students")
            };

            foreach (var rootPath in _rootPaths.Values)
                Directory.CreateDirectory(rootPath);
        }

        public async Task<string> SaveAsync(StorageArea area, string fileExtension, Stream content, CancellationToken cancellationToken = default)
        {
            var storedFileName = $"{Guid.NewGuid():N}{fileExtension}";
            var fullPath = GetSafePath(area, storedFileName);

            await using var target = new FileStream(
                fullPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                FileOptions.Asynchronous);

            await content.CopyToAsync(target, cancellationToken);

            return storedFileName;
        }

        public Task<Stream?> OpenReadAsync(StorageArea area, string storedPath, CancellationToken cancellationToken = default)
        {
            var fullPath = GetSafePath(area, storedPath);
            if (!File.Exists(fullPath))
                return Task.FromResult<Stream?>(null);

            Stream stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                81920,
                FileOptions.Asynchronous | FileOptions.SequentialScan);

            return Task.FromResult<Stream?>(stream);
        }

        public Task DeleteAsync(StorageArea area, string storedPath, CancellationToken cancellationToken = default)
        {
            var fullPath = GetSafePath(area, storedPath);
            if (File.Exists(fullPath))
                File.Delete(fullPath);

            return Task.CompletedTask;
        }

        private static string ResolvePath(string contentRootPath, string configuredPath, string defaultPath)
        {
            var configured = string.IsNullOrWhiteSpace(configuredPath) ? defaultPath : configuredPath;
            return Path.GetFullPath(Path.IsPathRooted(configured)
                ? configured
                : Path.Combine(contentRootPath, configured));
        }

        private string GetSafePath(StorageArea area, string storedPath)
        {
            if (!_rootPaths.TryGetValue(area, out var rootPath))
                throw new InvalidOperationException($"Storage area '{area}' is not configured.");

            var fullPath = Path.GetFullPath(Path.Combine(rootPath, storedPath));
            var rootWithSeparator = rootPath.EndsWith(Path.DirectorySeparatorChar)
                ? rootPath
                : rootPath + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Invalid storage path.");

            return fullPath;
        }
    }
}
