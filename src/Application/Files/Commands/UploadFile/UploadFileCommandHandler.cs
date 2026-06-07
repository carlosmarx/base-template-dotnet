using System.Security.Cryptography;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Files.Dtos;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;
using Microsoft.Extensions.Configuration;

namespace BaseTemplate.Application.Files.Commands.UploadFile;

public sealed class UploadFileCommandHandler(
    IApplicationDbContext db,
    IFileStorage storage,
    IConfiguration configuration)
{
    private static readonly long DefaultMaxBytes = 10 * 1024 * 1024; // 10 MB

    private static readonly HashSet<string> AllowedExtensions =
        [".jpg", ".jpeg", ".png", ".gif", ".pdf", ".txt", ".csv", ".xlsx", ".docx", ".zip"];

    private static readonly Dictionary<string, byte[]> MagicNumbers = new()
    {
        [".jpg"]  = [0xFF, 0xD8, 0xFF],
        [".jpeg"] = [0xFF, 0xD8, 0xFF],
        [".png"]  = [0x89, 0x50, 0x4E, 0x47],
        [".pdf"]  = [0x25, 0x50, 0x44, 0x46],
        [".gif"]  = [0x47, 0x49, 0x46],
        [".zip"]  = [0x50, 0x4B, 0x03, 0x04],
    };

    public async Task<Result<FileMetadataResponse>> Handle(
        UploadFileCommand command, CancellationToken cancellationToken = default)
    {
        var maxBytes = configuration.GetValue<long?>("Storage:MaxFileSizeBytes") ?? DefaultMaxBytes;

        if (command.SizeBytes > maxBytes)
            return Result<FileMetadataResponse>.Failure(
                Error.BusinessRule("FILE_TOO_LARGE", $"O arquivo excede o tamanho máximo permitido de {maxBytes / 1024 / 1024} MB."));

        var ext = Path.GetExtension(command.FileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(ext))
            return Result<FileMetadataResponse>.Failure(
                Error.BusinessRule("FILE_TYPE_NOT_ALLOWED", $"Extensão '{ext}' não é permitida."));

        if (MagicNumbers.TryGetValue(ext, out var magic))
        {
            var header = new byte[magic.Length];
            var read = await command.FileStream.ReadAsync(header, cancellationToken);
            if (read < magic.Length || !header.Take(magic.Length).SequenceEqual(magic))
                return Result<FileMetadataResponse>.Failure(
                    Error.BusinessRule("FILE_TYPE_NOT_ALLOWED", "O conteúdo do arquivo não corresponde à extensão declarada."));
            command.FileStream.Seek(0, SeekOrigin.Begin);
        }

        var hash = await ComputeHashAsync(command.FileStream, cancellationToken);
        command.FileStream.Seek(0, SeekOrigin.Begin);

        var storedName = await storage.SaveAsync(command.FileStream, command.FileName, command.ContentType, cancellationToken);

        var metadata = FileMetadata.Create(command.FileName, storedName, command.ContentType,
            command.SizeBytes, hash, command.OwnerId);
        db.FileMetadata.Add(metadata);
        await db.SaveChangesAsync(cancellationToken);

        return Result<FileMetadataResponse>.Success(new FileMetadataResponse(
            metadata.Id, metadata.OriginalName, metadata.ContentType,
            metadata.SizeBytes, metadata.OwnerId, metadata.CreatedAt));
    }

    private static async Task<string> ComputeHashAsync(Stream stream, CancellationToken ct)
    {
        var bytes = await SHA256.HashDataAsync(stream, ct);
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
