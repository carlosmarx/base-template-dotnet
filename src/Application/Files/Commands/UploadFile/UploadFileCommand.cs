using BaseTemplate.Application.Files.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Files.Commands.UploadFile;

public sealed record UploadFileCommand(
    Stream FileStream,
    string FileName,
    string ContentType,
    long SizeBytes,
    Guid? OwnerId);
