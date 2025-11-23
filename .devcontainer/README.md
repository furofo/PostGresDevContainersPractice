# Dev Container Setup Guide

This dev container provides a complete .NET 8.0 development environment that connects to the PostgreSQL database.

## Prerequisites

1. **PostgreSQL running in Docker**
   - The database must be running in a Docker container on the `postgres_air_network` network
   - Default credentials: `postgres` / `postgres`

## Getting Started

### Step 1: Start PostgreSQL

From the root of the project:

```bash
cd postgesInDockerImage
docker-compose down  # Stop if already running
docker-compose up -d # Start in detached mode
cd ..
```

Wait for PostgreSQL to be healthy:
```bash
docker inspect --format="{{.State.Health.Status}}" postgres_air
# Should output: healthy
```

### Step 2: Open in Dev Container

1. In VS Code, press `Cmd+Shift+P` (Mac) or `Ctrl+Shift+P` (Windows/Linux)
2. Select **"Dev Containers: Reopen in Container"**
3. Wait for the container to build and start
4. The container will automatically run `dotnet restore`

### Step 3: Run the Application

Inside the dev container terminal:

```bash
# Build the project
dotnet build

# Run the API
dotnet run
```

The API will start on `http://localhost:8080`

## Testing the API

### Using curl

```bash
# Get all airports (first 10)
curl http://localhost:8080/airport

# Search by city
curl "http://localhost:8080/airport?city=seattle"

# Search by airport code
curl "http://localhost:8080/airport?code=LAX"

# Get specific airport by code
curl http://localhost:8080/airport/SEA

# Limit results
curl "http://localhost:8080/airport?limit=5"
```

### Using Swagger UI

Open your browser and navigate to:
```
http://localhost:8080/swagger
```

This provides an interactive API documentation where you can test all endpoints.

## Environment Configuration

The dev container is pre-configured with:

- **POSTGRES_USER**: `postgres`
- **POSTGRES_PASSWORD**: `postgres`
- **Database Host**: `postgres_air` (container name on Docker network)
- **Database Port**: `5432`
- **Database Name**: `postgres_air`
- **API Port**: `8080` (HTTP only)

## Available Endpoints

| Method | Endpoint | Description | Query Params |
|--------|----------|-------------|--------------|
| GET | `/airport` | Get all airports | `city`, `code`, `limit` (default: 10) |
| GET | `/airport/{code}` | Get specific airport by code | - |

## Troubleshooting

### Cannot connect to database

1. Verify PostgreSQL is running:
   ```bash
   docker ps | grep postgres_air
   ```

2. Check PostgreSQL health:
   ```bash
   docker inspect postgres_air | grep -A 5 Health
   ```

3. Verify network exists:
   ```bash
   docker network ls | grep postgres_air_network
   ```

### Dev container won't start

1. Rebuild the container:
   - `Cmd+Shift+P` → "Dev Containers: Rebuild Container"

2. Check Docker Desktop is running

3. Verify you have the Dev Containers extension installed

## Quick Start Script

For convenience, use the provided script to restart PostgreSQL and open the dev container:

```bash
./setup-devcontainer.sh
```

This will:
1. Stop and restart PostgreSQL
2. Wait for it to become healthy
3. Reopen VS Code in the dev container

## Features

- ✅ .NET 8.0 SDK
- ✅ C# Dev Kit extensions
- ✅ PostgreSQL connectivity via Docker network
- ✅ EF Core with Npgsql
- ✅ Swagger/OpenAPI documentation
- ✅ SQL query tagging for observability
- ✅ HTTP-only mode (no HTTPS certificate issues)
