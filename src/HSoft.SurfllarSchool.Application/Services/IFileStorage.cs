namespace HSoft.SurfllarSchool.Application.Services
{
    public interface IFileStorage
    {
        Task<string> SaveAsync(StorageArea area, string fileExtension, Stream content, CancellationToken cancellationToken = default);
        Task<Stream?> OpenReadAsync(StorageArea area, string storedPath, CancellationToken cancellationToken = default);
        Task DeleteAsync(StorageArea area, string storedPath, CancellationToken cancellationToken = default);
    }
}
