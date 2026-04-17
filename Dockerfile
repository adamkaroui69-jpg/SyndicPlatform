# ======================================
# Stage 1: Build
# ======================================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files first for layer caching
COPY SyndicPlatform.sln ./
COPY Syndic.API/Syndic.API.csproj ./Syndic.API/
COPY Syndic.Domain/Syndic.Domain.csproj ./Syndic.Domain/
COPY Syndic.Infrastructure/Syndic.Infrastructure.csproj ./Syndic.Infrastructure/
COPY Syndic.Shared/Syndic.Shared.csproj ./Syndic.Shared/

# Restore dependencies (cached layer if .csproj unchanged)
RUN dotnet restore ./Syndic.API/Syndic.API.csproj

# Copy full source
COPY . .

# Build and publish in Release mode
RUN dotnet publish ./Syndic.API/Syndic.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ======================================
# Stage 2: Runtime (minimal image)
# ======================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy only published output from build stage
COPY --from=build /app/publish .

# Production environment
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:10000
ENV DOTNET_RUNNING_IN_CONTAINER=true

# Render uses port 10000 by default
EXPOSE 10000

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=15s --retries=3 \
    CMD curl -f http://localhost:10000/health || exit 1

# Run as non-root for security
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

ENTRYPOINT ["dotnet", "Syndic.API.dll"]
