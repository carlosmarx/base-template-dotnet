using BaseTemplate.Application.Permissions.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Permissions.Queries.GetPermissionById;

public sealed record GetPermissionByIdQuery(Guid Id);
