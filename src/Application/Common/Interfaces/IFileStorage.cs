namespace BaseTemplate.Application.Common.Interfaces;

public interface IFileStorage
{
    Task<string> SaveAsync(Stream stream, string fileName, string contentType, CancellationToken cancellationToken = default);
    Task<Stream> GetAsync(string storedName, CancellationToken cancellationToken = default);
    Task DeleteAsync(string storedName, CancellationToken cancellationToken = default);
}
