using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Files.Commands.UploadFile;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Files;

public sealed class UploadFileCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly IFileStorage _storage = Substitute.For<IFileStorage>();
    private readonly IConfiguration _config = Substitute.For<IConfiguration>();

    private UploadFileCommandHandler CreateHandler() => new(_db, _storage, _config);

    [Fact]
    public async Task Handle_FileTooLarge_ReturnsFileTooLarge()
    {
        _config.GetValue<long?>("Storage:MaxFileSizeBytes").Returns((long?)null);

        var command = new UploadFileCommand(
            Stream.Null, "file.txt", "text/plain", 11 * 1024 * 1024 + 1, Guid.NewGuid());

        var result = await CreateHandler().Handle(command);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("FILE_TOO_LARGE");
    }

    [Fact]
    public async Task Handle_DisallowedExtension_ReturnsTypeNotAllowed()
    {
        _config.GetValue<long?>("Storage:MaxFileSizeBytes").Returns((long?)null);

        var command = new UploadFileCommand(
            Stream.Null, "malware.exe", "application/octet-stream", 100, Guid.NewGuid());

        var result = await CreateHandler().Handle(command);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("FILE_TYPE_NOT_ALLOWED");
    }

    [Fact]
    public async Task Handle_ValidTxtFile_UploadsSuccessfully()
    {
        _config.GetValue<long?>("Storage:MaxFileSizeBytes").Returns((long?)null);
        _storage.SaveAsync(Arg.Any<Stream>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns("storage/path/file.txt");
        var filesSet = MockDbSetHelper.CreateMockDbSet<FileMetadata>([]);
        _db.FileMetadata.Returns(filesSet);

        var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("hello"));
        var command = new UploadFileCommand(stream, "test.txt", "text/plain", 5, Guid.NewGuid());

        var result = await CreateHandler().Handle(command);

        result.IsSuccess.Should().BeTrue();
        result.Value.OriginalName.Should().Be("test.txt");
    }

    [Fact]
    public async Task Handle_InvalidMagicNumber_ReturnsInvalidContent()
    {
        _config.GetValue<long?>("Storage:MaxFileSizeBytes").Returns((long?)null);

        var fakeJpg = new MemoryStream([0x00, 0x00, 0x00]); // wrong magic
        var command = new UploadFileCommand(fakeJpg, "image.jpg", "image/jpeg", 100, Guid.NewGuid());

        var result = await CreateHandler().Handle(command);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("FILE_TYPE_NOT_ALLOWED");
    }
}
