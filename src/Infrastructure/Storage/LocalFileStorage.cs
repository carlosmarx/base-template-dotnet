using BaseTemplate.Application.Common.Interfaces;

namespace BaseTemplate.Infrastructure.Storage;

internal sealed class LocalFileStorage : IFileStorage
{
    private readonly string _basePath;

    public LocalFileStorage(string basePath)
    {
        _basePath = basePath;
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> SaveAsync(Stream stream, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var storedName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";
        var fullPath = Path.Combine(_basePath, storedName);

        await using var fileStream = File.Create(fullPath);
        await stream.CopyToAsync(fileStream, cancellationToken);
        return storedName;
    }

    public Task<Stream> GetAsync(string storedName, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_basePath, storedName);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"File '{storedName}' not found.");

        return Task.FromResult<Stream>(File.OpenRead(fullPath));
    }

    public Task DeleteAsync(string storedName, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_basePath, storedName);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
        return Task.CompletedTask;
    }
}
