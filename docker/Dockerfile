FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Restore as distinct layer — only re-runs when .csproj files change
COPY BaseTemplate.slnx .
COPY src/Domain/BaseTemplate.Domain.csproj src/Domain/
COPY src/Application/BaseTemplate.Application.csproj src/Application/
COPY src/Infrastructure/BaseTemplate.Infrastructure.csproj src/Infrastructure/
COPY src/Api/BaseTemplate.Api.csproj src/Api/
RUN dotnet restore src/Api/BaseTemplate.Api.csproj

COPY src/ src/
RUN dotnet publish src/Api/BaseTemplate.Api.csproj \
    -c Release \
    -o /app \
    --no-restore \
    -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled AS runtime
WORKDIR /app

COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

ENTRYPOINT ["dotnet", "BaseTemplate.Api.dll"]
