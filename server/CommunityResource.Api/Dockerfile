# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY server/CommunityResource.Domain/CommunityResource.Domain.csproj server/CommunityResource.Domain/
COPY server/CommunityResource.Application/CommunityResource.Application.csproj server/CommunityResource.Application/
COPY server/CommunityResource.Infrastructure/CommunityResource.Infrastructure.csproj server/CommunityResource.Infrastructure/
COPY server/CommunityResource.Api/CommunityResource.Api.csproj server/CommunityResource.Api/

RUN dotnet restore server/CommunityResource.Api/CommunityResource.Api.csproj

COPY server/ server/

WORKDIR /src/server/CommunityResource.Api

RUN dotnet publish CommunityResource.Api.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "CommunityResource.Api.dll"]