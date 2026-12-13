# Build from the repository root:
#   docker build -f src/NovaCore.Inventory.DbMigrator/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "nuget.config", "./"]
COPY ["src/NovaCore.Inventory.Application/NovaCore.Inventory.Application.csproj", "src/NovaCore.Inventory.Application/"]
COPY ["src/NovaCore.Inventory.Domain/NovaCore.Inventory.Domain.csproj", "src/NovaCore.Inventory.Domain/"]
COPY ["src/NovaCore.Inventory.Infrastructure/NovaCore.Inventory.Infrastructure.csproj", "src/NovaCore.Inventory.Infrastructure/"]
COPY ["src/NovaCore.Inventory.Persistence/NovaCore.Inventory.Persistence.csproj", "src/NovaCore.Inventory.Persistence/"]
COPY ["src/NovaCore.Inventory.DbMigrator/NovaCore.Inventory.DbMigrator.csproj", "src/NovaCore.Inventory.DbMigrator/"]

# The feed credential only exists during this step and is never stored in a layer
RUN --mount=type=secret,id=nuget_token     env "NuGetPackageSourceCredentials_github-nova=Username=docker;Password=$(cat /run/secrets/nuget_token)"     dotnet restore "src/NovaCore.Inventory.DbMigrator/NovaCore.Inventory.DbMigrator.csproj"

COPY src/ src/

RUN dotnet publish "src/NovaCore.Inventory.DbMigrator/NovaCore.Inventory.DbMigrator.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "NovaCore.Inventory.DbMigrator.dll"]
