FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/Shared/Hydronic.Contracts/Hydronic.Contracts.csproj Shared/Hydronic.Contracts/
COPY src/Services/Alerting/Alerting.Api/Alerting.Api.csproj Services/Alerting/Alerting.Api/
RUN dotnet restore Services/Alerting/Alerting.Api/Alerting.Api.csproj

COPY src/Shared/Hydronic.Contracts/ Shared/Hydronic.Contracts/
COPY src/Services/Alerting/Alerting.Api/ Services/Alerting/Alerting.Api/
RUN dotnet publish Services/Alerting/Alerting.Api/Alerting.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Alerting.Api.dll"]
