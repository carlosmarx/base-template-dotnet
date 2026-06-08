using BaseTemplate.Application.Users.Commands.CreateUser;
using FluentAssertions;

namespace BaseTemplate.UnitTests.Application.Users;

public sealed class CreateUserValidatorTests
{
    private readonly CreateUserCommandValidator _validator = new();

    [Fact]
    public async Task Validate_ValidCommand_Passes()
    {
        var cmd = new CreateUserCommand("João", "Silva", "joao@test.com", "Senha@123!", null);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "Silva", "e@t.com", "Senha@123!")]
    [InlineData("João", "", "e@t.com", "Senha@123!")]
    [InlineData("João", "Silva", "not-an-email", "Senha@123!")]
    [InlineData("João", "Silva", "e@t.com", "short1!")]
    [InlineData("João", "Silva", "e@t.com", "nouppercase1!")]
    [InlineData("João", "Silva", "e@t.com", "NOLOWERCASE1!")]
    [InlineData("João", "Silva", "e@t.com", "NoNumber!!")]
    [InlineData("João", "Silva", "e@t.com", "NoSymbol123")]
    public async Task Validate_InvalidData_Fails(string fn, string ln, string email, string pwd)
    {
        var cmd = new CreateUserCommand(fn, ln, email, pwd, null);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeFalse();
    }
}
