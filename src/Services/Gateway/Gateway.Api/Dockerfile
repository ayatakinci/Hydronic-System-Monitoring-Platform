FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/Services/Gateway/Gateway.Api/Gateway.Api.csproj Services/Gateway/Gateway.Api/
RUN dotnet restore Services/Gateway/Gateway.Api/Gateway.Api.csproj

COPY src/Services/Gateway/Gateway.Api/ Services/Gateway/Gateway.Api/
RUN dotnet publish Services/Gateway/Gateway.Api/Gateway.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Gateway.Api.dll"]
