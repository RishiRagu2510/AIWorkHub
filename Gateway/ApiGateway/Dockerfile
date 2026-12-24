# ==========================================
# Build Stage - ApiGateway
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution build properties
COPY Directory.Build.props Directory.Packages.props global.json ./

# Copy gateway source code
COPY Gateway/ApiGateway/ Gateway/ApiGateway/
COPY Shared/Hosting/ Shared/Hosting/

# Publish ApiGateway
RUN dotnet publish Gateway/ApiGateway/ApiGateway.csproj -c Release -o /app/publish

# ==========================================
# Runtime Stage
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS="http://0.0.0.0:5204"
EXPOSE 5204

ENTRYPOINT ["dotnet", "ApiGateway.dll"]
