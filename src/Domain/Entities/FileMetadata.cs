using BaseTemplate.Domain.Abstractions;

namespace BaseTemplate.Domain.Entities;

public sealed class FileMetadata : BaseEntity
{
    private FileMetadata() { }

    public string OriginalName { get; private set; } = string.Empty;
    public string StoredName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public long SizeBytes { get; private set; }
    public string Hash { get; private set; } = string.Empty;
    public Guid? OwnerId { get; private set; }

    public User? Owner { get; private set; }

    public static FileMetadata Create(
        string originalName,
        string storedName,
        string contentType,
        long sizeBytes,
        string hash,
        Guid? ownerId = null) =>
        new()
        {
            OriginalName = originalName,
            StoredName = storedName,
            ContentType = contentType,
            SizeBytes = sizeBytes,
            Hash = hash,
            OwnerId = ownerId
        };
}
