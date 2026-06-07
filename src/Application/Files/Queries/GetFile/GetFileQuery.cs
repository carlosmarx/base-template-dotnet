using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Files.Queries.GetFile;

public sealed record GetFileQuery(Guid Id);

public sealed record FileDownloadResult(Stream Stream, string ContentType, string FileName);
