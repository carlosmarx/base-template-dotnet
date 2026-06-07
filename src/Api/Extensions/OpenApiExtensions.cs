namespace BaseTemplate.Api.Extensions;

public static class OpenApiExtensions
{
    public static IServiceCollection AddOpenApiWithJwt(this IServiceCollection services)
    {
        services.AddOpenApi("v1", options =>
        {
            options.AddDocumentTransformer((doc, _, _) =>
            {
                doc.Info.Title = "BaseTemplate API";
                doc.Info.Version = "v1";
                doc.Info.Description = "Template base corporativo para APIs .NET 10";
                return Task.CompletedTask;
            });
        });

        return services;
    }
}
