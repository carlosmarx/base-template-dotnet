using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Settings.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Settings.Queries.GetSettings;

public sealed record GetSettingsQuery(PaginationQuery Pagination);
