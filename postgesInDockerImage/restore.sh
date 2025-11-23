#!/bin/bash
set -e

echo "Waiting for PostgreSQL to be ready..."
until pg_isready -U postgres; do
  sleep 1
done

echo "Creating docker database..."
psql -U postgres -c "CREATE DATABASE docker;"
echo "Docker database created successfully!"

echo "Restoring database from backup..."
pg_restore -U postgres -d postgres_air -v /docker-entrypoint-initdb.d/postgres_air_2023.backup

echo "Database restore completed!"
