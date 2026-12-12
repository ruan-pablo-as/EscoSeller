# Build context: src/back-end (Render "Root Directory").
# Exact versions, so every build uses the same runtime and each .NET patch arrives as a Dependabot PR (D-76).
FROM mcr.microsoft.com/dotnet/sdk:10.0.405 AS build
WORKDIR /src
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

# Restore first so this layer is cached while only source files change.
COPY global.json Directory.Build.props Directory.Packages.props ./
COPY EscoSeller.Domain/EscoSeller.Domain.csproj EscoSeller.Domain/
COPY EscoSeller.Application/EscoSeller.Application.csproj EscoSeller.Application/
COPY EscoSeller.Infra.Data/EscoSeller.Infra.Data.csproj EscoSeller.Infra.Data/
COPY EscoSeller.Infra.ExternalServices/EscoSeller.Infra.ExternalServices.csproj EscoSeller.Infra.ExternalServices/
COPY EscoSeller.Infra.Artifacts/EscoSeller.Infra.Artifacts.csproj EscoSeller.Infra.Artifacts/
COPY EscoSeller.WebApi/EscoSeller.WebApi.csproj EscoSeller.WebApi/
RUN dotnet restore EscoSeller.WebApi/EscoSeller.WebApi.csproj

COPY . .
RUN dotnet publish EscoSeller.WebApi/EscoSeller.WebApi.csproj -c Release -o /app/publish --no-restore -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
# Non-root user provided by the official image.
USER $APP_UID
# Render sets PORT at runtime (handled in Program.cs); 8080 is the local default.
EXPOSE 8080
ENTRYPOINT ["dotnet", "EscoSeller.WebApi.dll"]
