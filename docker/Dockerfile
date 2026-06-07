FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY BaseTemplate.slnx .
COPY src/Domain/BaseTemplate.Domain.csproj src/Domain/
COPY src/Application/BaseTemplate.Application.csproj src/Application/
COPY src/Infrastructure/BaseTemplate.Infrastructure.csproj src/Infrastructure/
COPY src/Api/BaseTemplate.Api.csproj src/Api/

RUN dotnet restore src/Api/BaseTemplate.Api.csproj

COPY src/ src/
RUN dotnet publish src/Api/BaseTemplate.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN groupadd --system appgroup && useradd --system --gid appgroup appuser
USER appuser

COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "BaseTemplate.Api.dll"]
