# ==========================================
# Build Stage - Jira Service
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution build properties
COPY Directory.Build.props Directory.Packages.props global.json ./

# Copy shared libraries and service code (including referenced contracts)
COPY Shared/ Shared/
COPY db-changes/ db-changes/
COPY Services/IdentityTenant/IdentityTenant.Contracts/ Services/IdentityTenant/IdentityTenant.Contracts/
COPY Services/Jira/ Services/Jira/

# Publish Jira API
RUN dotnet publish Services/Jira/Jira.Api/Jira.Api.csproj -c Release -o /app/publish

# ==========================================
# Runtime Stage
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS="http://0.0.0.0:5148"
EXPOSE 5148

ENTRYPOINT ["dotnet", "Jira.Api.dll"]
