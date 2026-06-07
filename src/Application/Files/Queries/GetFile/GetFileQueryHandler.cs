using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Files.Queries.GetFile;

public sealed class GetFileQueryHandler(IApplicationDbContext db, IFileStorage storage)
{
    public async Task<Result<FileDownloadResult>> Handle(
        GetFileQuery query, CancellationToken cancellationToken = default)
    {
        var metadata = await db.FileMetadata
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == query.Id, cancellationToken);

        if (metadata is null)
            return Result<FileDownloadResult>.Failure(Error.NotFound("File", query.Id.ToString()));

        var stream = await storage.GetAsync(metadata.StoredName, cancellationToken);

        return Result<FileDownloadResult>.Success(
            new FileDownloadResult(stream, metadata.ContentType, metadata.OriginalName));
    }
}
