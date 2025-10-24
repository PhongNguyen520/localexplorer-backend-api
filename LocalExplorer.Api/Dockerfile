#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

#Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
#For more information, please see https://aka.ms/containercompat
# Base image dùng ASP.NET 8.0 Linux
# Stage 1: build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy csproj trước để cache restore
COPY LocalExplorer.Api/LocalExplorer.Api.csproj LocalExplorer.Api/
RUN dotnet restore "LocalExplorer.Api/LocalExplorer.Api.csproj"

# Copy toàn bộ source
COPY . .
WORKDIR /src/LocalExplorer.Api
RUN dotnet build "LocalExplorer.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Stage 2: publish
FROM build AS publish
RUN dotnet publish "LocalExplorer.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Stage 3: runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LocalExplorer.Api.dll"]
