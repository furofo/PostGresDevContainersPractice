# PostgreSQL Docker Setup with Backup Restore

This setup runs PostgreSQL 14 in Docker and automatically restores from a backup file.

## Prerequisites

- Docker Desktop installed and running
- The backup file `postgres_air_2023.backup` in this directory

## Get the Database Backup File

The `postgres_air_2023.backup` file is **NOT included in this repository** due to its size (>100 MB).

### Download the backup file:

**Option 1: PostgresAir Sample Database** (Official Source)
```bash
# Download from the PostgreSQL tutorial repository
wget https://postgrespro.com/education/demodb/postgres_air_2023.backup.gz
gunzip postgres_air_2023.backup.gz
```

**Option 2: Alternative sources**
- Check the original PostgresAir documentation: https://postgrespro.com/education/demodb
- Download from course materials if provided by your instructor

**After downloading:**
Place the `postgres_air_2023.backup` file in this directory (`postgesInDockerImage/`)

## Files

- `docker-compose.yml` - Docker configuration
- `restore.sh` - Backup restore script
- `postgres_air_2023.backup` - Your database backup (download separately)

---

## Step 1: Stop Existing PostgreSQL (if running)

If you have PostgreSQL running locally on port 5432, you need to stop it first.

### Check if port 5432 is in use:
```bash
lsof -i :5432
```

### Option A: Stop PostgreSQL service temporarily
```bash
brew services stop postgresql
```

### Option B: Kill the specific process
Find the process ID (PID) from the `lsof` command above, then:
```bash
kill <PID>
```

For example, if PID is 1234:
```bash
kill 1234
```

---

## Step 2: Start the Docker Container

```bash
docker-compose up -d
```

This will:
1. Download PostgreSQL 14 image (first time only)
2. Create and start the container
3. Create the `postgres_air` database and restore from backup
4. Create an empty `docker` database (to distinguish from local installations)

---

## Step 3: Monitor the Restore Process

Watch the logs to see the restore progress:
```bash
docker-compose logs -f
```

Press `Ctrl+C` to exit the logs when done.

---

## Step 4: Connect to the Database

### Connection Details
- **Host:** `localhost`
- **Port:** `5432`
- **Database:** `postgres_air` (with restored data) or `docker` (empty database)
- **Username:** `postgres`
- **Password:** `postgres`

### Connect via psql:
```bash
# Connect to postgres_air (restored data)
psql -h localhost -U postgres -d postgres_air

# Connect to docker (empty database)
psql -h localhost -U postgres -d docker
```

### Connect via connection string:
```
# postgres_air database
postgresql://postgres:postgres@localhost:5432/postgres_air

# docker database
postgresql://postgres:postgres@localhost:5432/docker
```

---

## Useful Commands

### Check container status:
```bash
docker-compose ps
```

### View logs:
```bash
docker-compose logs -f
```

### Stop the container:
```bash
docker-compose down
```

### Stop and remove all data:
```bash
docker-compose down -v
```

### Restart the container:
```bash
docker-compose restart
```

### Access PostgreSQL shell inside container:
```bash
docker exec -it postgres_air psql -U postgres -d postgres_air
```

---

## Troubleshooting

### Port 5432 already in use
- Make sure local PostgreSQL is stopped (see Step 1)
- Check for other Docker containers using the port: `docker ps`

### Container won't start
- Check logs: `docker-compose logs`
- Verify Docker Desktop is running
- Ensure all files are in the same directory

### Restore failed
- Check logs for specific error messages
- Verify the backup file is not corrupted
- Make sure the backup file has read permissions

### Reset everything
```bash
docker-compose down -v
docker-compose up -d
```

---

## Notes

- Database data persists in a Docker volume even when the container stops
- The restore only happens on the first startup
- To restore again, remove the volume: `docker-compose down -v` then `docker-compose up -d`
