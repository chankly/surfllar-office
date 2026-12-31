namespace HSoft.SurfllarSchool.Application.Services
{
    public interface IFileStorage
    {
        Task<string> SaveAsync(string fileExtension, Stream content, CancellationToken cancellationToken = default);
        Task<Stream?> OpenReadAsync(string storedPath, CancellationToken cancellationToken = default);
        Task DeleteAsync(string storedPath, CancellationToken cancellationToken = default);
    }
}
