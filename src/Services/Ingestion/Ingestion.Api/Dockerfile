FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/Shared/Hydronic.Contracts/Hydronic.Contracts.csproj Shared/Hydronic.Contracts/
COPY src/Services/Ingestion/Ingestion.Api/Ingestion.Api.csproj Services/Ingestion/Ingestion.Api/
RUN dotnet restore Services/Ingestion/Ingestion.Api/Ingestion.Api.csproj

COPY src/Shared/Hydronic.Contracts/ Shared/Hydronic.Contracts/
COPY src/Services/Ingestion/Ingestion.Api/ Services/Ingestion/Ingestion.Api/
RUN dotnet publish Services/Ingestion/Ingestion.Api/Ingestion.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Ingestion.Api.dll"]
