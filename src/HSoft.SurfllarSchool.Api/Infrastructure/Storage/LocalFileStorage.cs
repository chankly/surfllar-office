using HSoft.SurfllarSchool.Application.Options;
using HSoft.SurfllarSchool.Application.Services;
using Microsoft.Extensions.Options;

namespace HSoft.SurfllarSchool.Api.Infrastructure.Storage
{
    public sealed class LocalFileStorage : IFileStorage
    {
        private readonly string _rootPath;

        public LocalFileStorage(IOptions<ApplicationOptions> options, IHostEnvironment environment)
        {
            var configured = string.IsNullOrWhiteSpace(options.Value.StorageOptions.AttachmentsPath)
                ? "storage/attachments"
                : options.Value.StorageOptions.AttachmentsPath;

            _rootPath = Path.GetFullPath(Path.IsPathRooted(configured)
                ? configured
                : Path.Combine(environment.ContentRootPath, configured));

            Directory.CreateDirectory(_rootPath);
        }

        public async Task<string> SaveAsync(string fileExtension, Stream content, CancellationToken cancellationToken = default)
        {
            var storedFileName = $"{Guid.NewGuid():N}{fileExtension}";
            var fullPath = GetSafePath(storedFileName);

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

        public Task<Stream?> OpenReadAsync(string storedPath, CancellationToken cancellationToken = default)
        {
            var fullPath = GetSafePath(storedPath);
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

        public Task DeleteAsync(string storedPath, CancellationToken cancellationToken = default)
        {
            var fullPath = GetSafePath(storedPath);
            if (File.Exists(fullPath))
                File.Delete(fullPath);

            return Task.CompletedTask;
        }

        private string GetSafePath(string storedPath)
        {
            var fullPath = Path.GetFullPath(Path.Combine(_rootPath, storedPath));
            var rootWithSeparator = _rootPath.EndsWith(Path.DirectorySeparatorChar)
                ? _rootPath
                : _rootPath + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Invalid storage path.");

            return fullPath;
        }
    }
}
