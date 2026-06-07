using BaseTemplate.Application.Settings.Dtos;
using BaseTemplate.Domain.Common;

namespace BaseTemplate.Application.Settings.Queries.GetSettingByKey;

public sealed record GetSettingByKeyQuery(string Key);
