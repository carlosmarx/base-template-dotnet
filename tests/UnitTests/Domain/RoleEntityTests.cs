using BaseTemplate.Domain.Entities;
using FluentAssertions;

namespace BaseTemplate.UnitTests.Domain;

public sealed class RoleEntityTests
{
    [Fact]
    public void Create_ValidData_SetsProperties()
    {
        var role = Role.Create("Administrator", "Admin role", isSystem: true);

        role.Name.Should().Be("Administrator");
        role.Description.Should().Be("Admin role");
        role.IsSystem.Should().BeTrue();
    }

    [Fact]
    public void Create_NonSystem_DefaultsToFalse()
    {
        var role = Role.Create("Editor");
        role.IsSystem.Should().BeFalse();
    }

    [Fact]
    public void Update_ChangesNameAndDescription()
    {
        var role = Role.Create("OldName", "OldDesc");
        role.Update("NewName", "NewDesc");

        role.Name.Should().Be("NewName");
        role.Description.Should().Be("NewDesc");
    }
}
