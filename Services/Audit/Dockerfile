# ==========================================
# Build Stage - Audit Service
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution build properties
COPY Directory.Build.props Directory.Packages.props global.json ./

# Copy shared libraries and service code
COPY Shared/ Shared/
COPY Services/Audit/ Services/Audit/

# Publish Audit API
RUN dotnet publish Services/Audit/Audit.Api/Audit.Api.csproj -c Release -o /app/publish

# ==========================================
# Runtime Stage
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS="http://0.0.0.0:5067"
EXPOSE 5067

ENTRYPOINT ["dotnet", "Audit.Api.dll"]
