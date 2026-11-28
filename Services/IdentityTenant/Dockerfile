# ==========================================
# Build Stage - IdentityTenant Service
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution build properties
COPY Directory.Build.props Directory.Packages.props global.json ./

# Copy shared libraries and service code
COPY Shared/ Shared/
COPY db-changes/ db-changes/
COPY Services/IdentityTenant/ Services/IdentityTenant/

# Publish IdentityTenant API
RUN dotnet publish Services/IdentityTenant/IdentityTenant.Api/IdentityTenant.Api.csproj -c Release -o /app/publish

# ==========================================
# Runtime Stage
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS="http://0.0.0.0:5233"
EXPOSE 5233

ENTRYPOINT ["dotnet", "IdentityTenant.Api.dll"]
