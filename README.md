# AIWorkHub

AIWorkHub is organized as a .NET backend with independently bounded services, a
separate API gateway, shared building blocks, database assets, and deployment
configuration.

## Repository structure

- `Services/`: service implementation, service tests, and per-service Dockerfiles.
- `Gateway/` and `Shared/`: API gateway and technical libraries.
- `Tests/integration/`: cross-service backend tests.
- `db-changes/`: centralized migrations grouped by service.
- `docker-compose.yml`: all services and local infrastructure.
- `Dockerfile`: all-in-one cloud/Render container.
- `Infrastructure/`: shared database provisioning.
- `Scripts/`: development and database operations.

See [contributing](CONTRIBUTING.md) for contribution guidance.

`AIWorkHub.sln` includes all backend projects. Shared build settings and package
versions live in `Directory.Build.props` and `Directory.Packages.props`.

## Authentication

IdentityTenant is the single user sign-in and session service. It handles
Google/password login and issues AIWorkHub access tokens. Jira, Audit, and
AIAgent do not implement separate user login flows; they validate incoming
bearer tokens using the shared `Shared/Authentication`
library. Services do not call IdentityTenant for every request just to verify a
token. Jira's `Integrations/IdentityTenant` adapters call IdentityTenant
directory endpoints when Jira needs user or approver details; they are service
integrations, not authentication providers. AIAgent also calls IdentityTenant
for business operations that need directory data, but derives the current
caller from the locally validated token.

Configure the same JWT signing key in IdentityTenant and each token-validating
service through secret storage or `Jwt__SigningKey`; do not commit the key.
AIAgent's local development issuer and audience are in
`Services/AIAgent/AIAgent.Api/appsettings.Development.json`.

## Build and test

From the repository root, build the solution:

```sh
dotnet build AIWorkHub.sln
```

Run its tests with:

```sh
dotnet test AIWorkHub.sln
```

Some integration tests require Docker to be running. PostgreSQL setup and reset
guidance is in [`Infrastructure/database/postgres/README.md`](Infrastructure/database/postgres/README.md).

## Docker deployment

Each service Dockerfile uses the repository root as its build context. The root Dockerfile publishes all six applications into one cloud/Render container and exposes the gateway through `PORT` (default `5204`). Supply external database and provider settings to that container using .NET environment variable names such as `ConnectionStrings__IdentityTenant` and `Jwt__SigningKey`.

For separate local containers:

```sh
cp .env.example .env
# Fill in passwords, JWT_SIGNING_KEY, ONBOARDING_APPROVAL_KEY, and provider settings.
docker compose up -d --wait postgres mongodb redis kafka minio
python3 Scripts/database/apply.py --apply  # EF Core migrations and reference seeders
docker compose up -d --build
```

The gateway is at `http://localhost:5204`. Service ports are IdentityTenant `5233`, Jira `5148`, Persona `5234`, Audit `5067`, and AIAgent `5250`. Compose overrides gateway destinations and service URLs with Docker DNS names. Persona currently uses the IdentityTenant database; its migration directory documents that ownership.

Kafka topics and optional MongoDB/MinIO assets still need their existing provisioning steps. See `Infrastructure/database/` and `db-changes/aiagent-service/mongodb/`. Starting Compose does not apply SQL migrations automatically. Existing local infrastructure credentials can be copied from `Infrastructure/docker/.env` into the root `.env`; keep those values consistent with existing Docker volumes.
