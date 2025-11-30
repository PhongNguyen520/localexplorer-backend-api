# ===========================
# Stage 1: Restore & Build
# ===========================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release

WORKDIR /src

# Copy csproj trước để cache restore
COPY LocalExplorer.Api/LocalExplorer.Api.csproj LocalExplorer.Api/
RUN dotnet restore LocalExplorer.Api/LocalExplorer.Api.csproj

# Copy toàn bộ source
COPY . .

WORKDIR /src/LocalExplorer.Api
RUN dotnet build LocalExplorer.Api.csproj -c $BUILD_CONFIGURATION -o /app/build

# ===========================
# Stage 2: Publish
# ===========================
FROM build AS publish
RUN dotnet publish LocalExplorer.Api.csproj -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# ===========================
# Stage 3: Runtime Image
# ===========================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Copy publish output
COPY --from=publish /app/publish .

# Define exposed ports (optional, helpful for docs/dev)
EXPOSE 8080

# Environment config (docker compose sẽ override)
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Docker

ENTRYPOINT ["dotnet", "LocalExplorer.Api.dll"]
