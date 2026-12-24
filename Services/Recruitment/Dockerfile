# ==========================================
# Build Stage - Recruitment Service
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution build properties
COPY Directory.Build.props Directory.Packages.props global.json ./

# Copy shared libraries and service code (including referenced contracts)
COPY Shared/ Shared/
COPY db-changes/ db-changes/
COPY Services/IdentityTenant/IdentityTenant.Contracts/ Services/IdentityTenant/IdentityTenant.Contracts/
COPY Services/Recruitment/ Services/Recruitment/

# Publish Recruitment API
RUN dotnet publish Services/Recruitment/Recruitment.Api/Recruitment.Api.csproj -c Release -o /app/publish

# ==========================================
# Runtime Stage
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS="http://0.0.0.0:5260"
EXPOSE 5260

ENTRYPOINT ["dotnet", "Recruitment.Api.dll"]
