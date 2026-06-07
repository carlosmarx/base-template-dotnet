using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Permissions.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Permissions.Queries.GetPermissions;

public sealed record GetPermissionsQuery(PaginationQuery Pagination, string? Resource = null);
