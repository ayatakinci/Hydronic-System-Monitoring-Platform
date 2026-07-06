FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/Shared/Hydronic.Contracts/Hydronic.Contracts.csproj Shared/Hydronic.Contracts/
COPY src/Services/Telemetry/Telemetry.Api/Telemetry.Api.csproj Services/Telemetry/Telemetry.Api/
RUN dotnet restore Services/Telemetry/Telemetry.Api/Telemetry.Api.csproj

COPY src/Shared/Hydronic.Contracts/ Shared/Hydronic.Contracts/
COPY src/Services/Telemetry/Telemetry.Api/ Services/Telemetry/Telemetry.Api/
RUN dotnet publish Services/Telemetry/Telemetry.Api/Telemetry.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Telemetry.Api.dll"]
