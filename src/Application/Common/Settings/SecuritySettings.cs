namespace BaseTemplate.Application.Common.Settings;

public sealed class SecuritySettings
{
    public int BruteForceMaxAttempts { get; set; } = 5;
    public int BruteForceLockoutMinutes { get; set; } = 15;
    public int RefreshTokenExpirationDays { get; set; } = 7;
    public int AccessTokenExpirationMinutes { get; set; } = 15;
}
