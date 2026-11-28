# ==========================================
# Build Stage - Persona Service
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution build properties
COPY Directory.Build.props Directory.Packages.props global.json ./

# Copy shared libraries and dependencies
COPY Shared/ Shared/
COPY Services/IdentityTenant/ Services/IdentityTenant/
COPY Services/Persona/ Services/Persona/

# Publish Persona API
RUN dotnet publish Services/Persona/Persona.Api/Persona.Api.csproj -c Release -o /app/publish

# ==========================================
# Runtime Stage
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS="http://0.0.0.0:5234"
EXPOSE 5234

ENTRYPOINT ["dotnet", "Persona.Api.dll"]
