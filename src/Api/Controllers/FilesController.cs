using BaseTemplate.Api.Authorization;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Files.Commands.DeleteFile;
using BaseTemplate.Application.Files.Commands.UploadFile;
using BaseTemplate.Application.Files.Queries.GetFile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaseTemplate.Api.Controllers;

[Authorize]
public sealed class FilesController(
    UploadFileCommandHandler uploadHandler,
    GetFileQueryHandler getFileHandler,
    DeleteFileCommandHandler deleteFileHandler,
    ICurrentUser currentUser) : ApiController
{
    [HttpPost]
    [HasPermission("files.create")]
    [RequestSizeLimit(12 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest("Nenhum arquivo enviado.");

        await using var stream = file.OpenReadStream();
        var command = new UploadFileCommand(
            stream, file.FileName, file.ContentType, file.Length, currentUser.Id);

        var result = await uploadHandler.Handle(command, cancellationToken);
        return FromResult(result, data => Ok(data, "Upload realizado."));
    }

    [HttpGet("{id:guid}")]
    [HasPermission("files.read")]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var result = await getFileHandler.Handle(new GetFileQuery(id), cancellationToken);
        if (result.IsFailure) return HandleFileFailure(result.Error);

        var download = result.Value;
        return File(download.Stream, download.ContentType, download.FileName);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission("files.delete")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await deleteFileHandler.Handle(new DeleteFileCommand(id), cancellationToken);
        return FromResult(result);
    }

    private IActionResult HandleFileFailure(Domain.Common.Error error) =>
        error.Code.EndsWith("_NOT_FOUND")
            ? NotFound(new { success = false, message = error.Message })
            : StatusCode(500, new { success = false, message = error.Message });
}
