#!/bin/bash

echo "🔄 Restarting PostgreSQL..."
cd postgesInDockerImage
docker-compose down
docker-compose up -d
cd ..

echo "⏳ Waiting for PostgreSQL to be healthy..."
count=0
until [ $count -ge 30 ] || docker inspect --format="{{.State.Health.Status}}" postgres_air | grep -q healthy; do
    echo "Waiting for PostgreSQL to be healthy... ($count/30)"
    count=$((count+1))
    sleep 2
done

if docker inspect --format="{{.State.Health.Status}}" postgres_air | grep -q healthy; then
    echo "✅ PostgreSQL is healthy!"
    echo ""
    echo "🚀 Now opening VS Code and reopening in dev container..."
    code . --command "remote-containers.reopenInContainer"
else
    echo "❌ PostgreSQL failed to become healthy"
    exit 1
fi
