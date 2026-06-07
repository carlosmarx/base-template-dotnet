using BaseTemplate.Application.Users.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Users.Queries.GetUserById;

public sealed record GetUserByIdQuery(Guid Id);
