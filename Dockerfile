# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["BuilderManagementSystem.API/BuilderManagementSystem.API.csproj", "BuilderManagementSystem.API/"]
COPY ["BuilderManagementSystem.Application/BuilderManagementSystem.Application.csproj", "BuilderManagementSystem.Application/"]
COPY ["BuilderManagementSystem.Domain/BuilderManagementSystem.Domain.csproj", "BuilderManagementSystem.Domain/"]
COPY ["BuilderManagementSystem.Infrastructure/BuilderManagementSystem.Infrastructure.csproj", "BuilderManagementSystem.Infrastructure/"]

RUN dotnet restore "BuilderManagementSystem.API/BuilderManagementSystem.API.csproj"

# Copy the rest of the source code (excluding frontend via .dockerignore)
COPY . .

# Build and publish the API project
WORKDIR "/src/BuilderManagementSystem.API"
RUN dotnet publish "BuilderManagementSystem.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Environment variable to bind port
ENV PORT=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "BuilderManagementSystem.API.dll"]
