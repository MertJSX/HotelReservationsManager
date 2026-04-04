# Variables
PROJECT_NAME=HotelReservationsManager
TEST_PROJECT=Tests/HotelReservationsManager.Tests.csproj
CONFIG=Release

.PHONY: all build run test clean restore watch docker-build docker-up docker-down docker-logs docker-restart db-clean help

all: build

# Standard .NET commands
build:
	dotnet build -c $(CONFIG)

run:
	dotnet run

test:
	dotnet test $(TEST_PROJECT)

clean:
	dotnet clean
	rm -rf bin/ obj/ Tests/bin/ Tests/obj/

restore:
	dotnet restore

watch:
	dotnet watch run

# Docker commands
docker-build:
	docker compose build

docker-up:
	docker compose up -d

docker-down:
	docker compose down

docker-logs:
	docker compose logs -f

docker-restart:
	docker compose restart

# Database maintenance
db-clean:
	rm -f database.db database.db-shm database.db-wal

help:
	@echo "Available commands:"
	@echo "  make build          - Build the project"
	@echo "  make run            - Run the application locally"
	@echo "  make test           - Run unit tests"
	@echo "  make clean          - Clean build artifacts"
	@echo "  make restore        - Restore dependencies"
	@echo "  make watch          - Run with hot reload"
	@echo "  make docker-build   - Build Docker images"
	@echo "  make docker-up      - Start containers in background"
	@echo "  make docker-down    - Stop and remove containers"
	@echo "  make docker-logs    - Follow container logs"
	@echo "  make docker-restart - Restart containers"
	@echo "  make db-clean       - Delete the SQLite database files"
