using BaseTemplate.Domain.Entities;
using FluentAssertions;

namespace BaseTemplate.UnitTests.Domain;

public sealed class UserEntityTests
{
    [Fact]
    public void Create_ValidData_SetsProperties()
    {
        var user = User.Create("João", "Silva", "joao@test.com", "hash");

        user.FirstName.Should().Be("João");
        user.LastName.Should().Be("Silva");
        user.Email.Should().Be("joao@test.com");
        user.IsActive.Should().BeTrue();
        user.IsDeleted.Should().BeFalse();
        user.AccessFailedCount.Should().Be(0);
    }

    [Fact]
    public void FullName_ReturnsCombinedName()
    {
        var user = User.Create("João", "Silva", "joao@test.com", "hash");
        user.FullName.Should().Be("João Silva");
    }

    [Fact]
    public void Activate_SetsIsActiveTrue()
    {
        var user = User.Create("A", "B", "a@b.com", "hash");
        user.Deactivate();
        user.Activate();
        user.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Deactivate_SetsIsActiveFalse()
    {
        var user = User.Create("A", "B", "a@b.com", "hash");
        user.Deactivate();
        user.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Delete_SetsIsDeletedAndTimestamp()
    {
        var user = User.Create("A", "B", "a@b.com", "hash");
        var deletedBy = Guid.NewGuid();
        user.Delete(deletedBy);

        user.IsDeleted.Should().BeTrue();
        user.DeletedAt.Should().NotBeNull();
        user.DeletedBy.Should().Be(deletedBy);
    }

    [Fact]
    public void RecordFailedLogin_BelowMax_IncreasesCounter()
    {
        var user = User.Create("A", "B", "a@b.com", "hash");
        user.RecordFailedLogin(5, TimeSpan.FromMinutes(15));

        user.AccessFailedCount.Should().Be(1);
        user.IsLockedOut().Should().BeFalse();
    }

    [Fact]
    public void RecordFailedLogin_AtMax_LocksAccount()
    {
        var user = User.Create("A", "B", "a@b.com", "hash");
        for (var i = 0; i < 5; i++)
            user.RecordFailedLogin(5, TimeSpan.FromMinutes(15));

        user.IsLockedOut().Should().BeTrue();
        user.LockoutEndAt.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public void RecordLogin_ResetsFailedCountAndUpdatesLastLogin()
    {
        var user = User.Create("A", "B", "a@b.com", "hash");
        user.RecordFailedLogin(5, TimeSpan.FromMinutes(15));
        user.RecordLogin();

        user.AccessFailedCount.Should().Be(0);
        user.LastLoginAt.Should().NotBeNull();
    }

    [Fact]
    public void ChangePassword_UpdatesHash()
    {
        var user = User.Create("A", "B", "a@b.com", "old_hash");
        user.ChangePassword("new_hash");
        user.PasswordHash.Should().Be("new_hash");
    }

    [Fact]
    public void Update_ChangesNameFields()
    {
        var user = User.Create("A", "B", "a@b.com", "hash");
        user.Update("Carlos", "Marx");
        user.FirstName.Should().Be("Carlos");
        user.LastName.Should().Be("Marx");
    }

    [Fact]
    public void ChangeEmail_UpdatesEmailLowercase()
    {
        var user = User.Create("A", "B", "a@b.com", "hash");
        user.ChangeEmail("NEW@EMAIL.COM");
        user.Email.Should().Be("new@email.com");
    }
}
