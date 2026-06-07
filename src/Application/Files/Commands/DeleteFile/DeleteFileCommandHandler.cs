using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Files.Commands.DeleteFile;

public sealed class DeleteFileCommandHandler(IApplicationDbContext db, IFileStorage storage)
{
    public async Task<Result> Handle(
        DeleteFileCommand command, CancellationToken cancellationToken = default)
    {
        var metadata = await db.FileMetadata
            .FirstOrDefaultAsync(f => f.Id == command.Id, cancellationToken);

        if (metadata is null)
            return Result.Failure(Error.NotFound("File", command.Id.ToString()));

        await storage.DeleteAsync(metadata.StoredName, cancellationToken);
        db.FileMetadata.Remove(metadata);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
