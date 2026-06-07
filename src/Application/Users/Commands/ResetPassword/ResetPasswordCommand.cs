using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Users.Commands.ResetPassword;

public sealed record ResetPasswordCommand(Guid UserId, string NewPassword);
