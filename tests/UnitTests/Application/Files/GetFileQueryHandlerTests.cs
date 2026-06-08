using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Files.Queries.GetFile;
using BaseTemplate.Domain.Entities;
using BaseTemplate.UnitTests.Common;
using FluentAssertions;
using NSubstitute;

namespace BaseTemplate.UnitTests.Application.Files;

public sealed class GetFileQueryHandlerTests
{
    private readonly IApplicationDbContext _db = Substitute.For<IApplicationDbContext>();
    private readonly IFileStorage _storage = Substitute.For<IFileStorage>();
    private GetFileQueryHandler CreateHandler() => new(_db, _storage);

    [Fact]
    public async Task Handle_FileExists_ReturnsStream()
    {
        var file = FileMetadata.Create("test.txt", "stored_name.txt", "text/plain", 100, "abc123hash");
        var dbSet = MockDbSetHelper.CreateMockDbSet<FileMetadata>([file]);
        _db.FileMetadata.Returns(dbSet);
        var stream = new MemoryStream([1, 2, 3]);
        _storage.GetAsync("stored_name.txt", Arg.Any<CancellationToken>()).Returns(stream);

        var result = await CreateHandler().Handle(new GetFileQuery(file.Id));

        result.IsSuccess.Should().BeTrue();
        result.Value.ContentType.Should().Be("text/plain");
        result.Value.FileName.Should().Be("test.txt");
    }

    [Fact]
    public async Task Handle_FileNotFound_ReturnsNotFound()
    {
        var dbSet = MockDbSetHelper.CreateMockDbSet<FileMetadata>([]);
        _db.FileMetadata.Returns(dbSet);

        var result = await CreateHandler().Handle(new GetFileQuery(Guid.NewGuid()));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().EndWith("_NOT_FOUND");
    }
}
