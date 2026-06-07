namespace BaseTemplate.Application.Files.Dtos;

public sealed record FileMetadataResponse(
    Guid Id,
    string OriginalName,
    string ContentType,
    long SizeBytes,
    Guid? OwnerId,
    DateTime CreatedAt);
