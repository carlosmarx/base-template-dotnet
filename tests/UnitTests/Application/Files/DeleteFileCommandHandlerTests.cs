using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Files.Commands.DeleteFile;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Files;

public sealed class DeleteFileCommandHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly IFileStorage _storage = Substitute.For<IFileStorage>();
    private DeleteFileCommandHandler CreateHandler() => new(_db, _storage);

    [Fact]
    public async Task Handle_FileExists_DeletesSuccessfully()
    {
        var file = FileMetadata.Create("test.txt", "stored_name.txt", "text/plain", 100, "abc123hash");
        var dbSet = MockDbSetHelper.CreateMockDbSet<FileMetadata>([file]);
        _db.FileMetadata.Returns(dbSet);

        var result = await CreateHandler().Handle(new DeleteFileCommand(file.Id));

        result.IsSuccess.Should().BeTrue();
        await _storage.Received(1).DeleteAsync("stored_name.txt", Arg.Any<CancellationToken>());
        dbSet.Received(1).Remove(file);
    }

    [Fact]
    public async Task Handle_FileNotFound_ReturnsNotFound()
    {
        var dbSet = MockDbSetHelper.CreateMockDbSet<FileMetadata>([]);
        _db.FileMetadata.Returns(dbSet);

        var result = await CreateHandler().Handle(new DeleteFileCommand(Guid.NewGuid()));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().EndWith("_NOT_FOUND");
    }
}
