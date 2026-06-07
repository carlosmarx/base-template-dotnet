using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Roles.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Roles.Queries.GetRoles;

public sealed record GetRolesQuery(PaginationQuery Pagination);
