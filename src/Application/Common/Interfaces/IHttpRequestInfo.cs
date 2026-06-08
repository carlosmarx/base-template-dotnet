namespace BaseTemplate.Application.Common.Interfaces;

public interface IHttpRequestInfo
{
    string? IpAddress { get; }
    string? UserAgent { get; }
}
