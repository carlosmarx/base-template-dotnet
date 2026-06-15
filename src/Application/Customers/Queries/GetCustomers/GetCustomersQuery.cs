using BaseTemplate.Application.Common.Models;

namespace BaseTemplate.Application.Customers.Queries.GetCustomers;

public sealed record GetCustomersQuery(PaginationQuery Pagination, bool? IsActive = null);
