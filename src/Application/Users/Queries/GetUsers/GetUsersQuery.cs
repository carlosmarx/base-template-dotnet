using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Users.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Users.Queries.GetUsers;

public sealed record GetUsersQuery(PaginationQuery Pagination, bool? IsActive = null);
